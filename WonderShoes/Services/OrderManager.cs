using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using WonderShoes.AppConstants;
using WonderShoes.AppModels;
using WonderShoes.Validators;

namespace WonderShoes.Services
{
    internal static class OrderManager
    {
        private static User GetCartOwner()
        {
            User user = UserSession.User;
            if (user == null)
            {
                return null;
            }

            return user.IsClient() ? user : UserSession.CartUser;
        }

        internal static bool CanAddToCart()
        {
            return GetCartOwner() != null;
        }

        public static Order CreateCart(User user)
        {
            var order = new Order { User = user, Status = Constant.Cart, Date = DateTime.Now };
            Program.context.Order.Add(order);
            Program.context.SaveChanges();
            return order;
        }

        public static Order GetCart()
        {
            User owner = GetCartOwner();
            if (owner == null)
            {
                return null;
            }

            return Program.context.Order
                .Where(order => order.UserId == owner.IdUser &&
                    order.Status == Constant.Cart && order.IdOrder > Constant.LastOrderInClosedPeriod)
                .OrderBy(order => order.IdOrder)
                .FirstOrDefault();
        }

        internal static Order GetOrCreateCart()
        {
            return GetCart() ?? CreateCart(GetCartOwner());
        }

        internal static void CreateOrUpdateOrderProduct(Order cart, Product product, double size, int amount)
        {
            OrderProduct position = cart.OrderProduct.FirstOrDefault(item =>
                item.ProductId == product.IdProduct && item.Size == size);

            if (position == null)
            {
                position = new OrderProduct
                {
                    Order = cart,
                    Product = product,
                    Size = size,
                    Amount = amount,
                    OrderProductPrice = product.GetPrice()
                };
                Program.context.OrderProduct.Add(position);
            }
            else
            {
                position.Amount = position.Amount.GetValueOrDefault() + amount;
            }

            Program.context.SaveChanges();
        }

        public static bool CartExists()
        {
            return GetCart() != null;
        }

        public static bool CanDelete(Order order)
        {
            if (order.IdOrder <= Constant.LastOrderInClosedPeriod)
            {
                return false;
            }

            User user = UserSession.User;
            return user.IsAdmin() || user.IsManager() ||
                (user.IsClient() && order.UserId == user.IdUser && order.Status == Constant.Cart);
        }

        public static bool CanEdit(Order order)
        {
            return UserSession.User.IsAdmin() && order.IdOrder > Constant.LastOrderInClosedPeriod;
        }

        public static bool CanEditAndConfirmCart(Order order)
        {
            if (order.Status != Constant.Cart || order.IdOrder <= Constant.LastOrderInClosedPeriod)
            {
                return false;
            }

            User user = UserSession.User;
            return user.IsAdmin() ||
                ((user.IsClient() || user.IsManager()) && GetCart()?.IdOrder == order.IdOrder);
        }

        internal static bool DeleteOrder(Order order)
        {
            if (!CanDelete(order) || !ConfirmRemoval())
            {
                return false;
            }

            using (var transaction = Program.context.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                Program.context.Order.Remove(order);
                Program.context.SaveChanges();
                ProductManager.RecalculateStock();
                transaction.Commit();
            }

            MessageBox.Show($"Заказ {order.IdOrder} удален.", "Удаление заказа",
                MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return true;
        }

        internal static bool DeleteOrderProduct(OrderProduct position)
        {
            if (!CanEditAndConfirmCart(position.Order) || !ConfirmRemoval())
            {
                return false;
            }

            int? productId = position.ProductId;
            Order order = position.Order;
            Program.context.OrderProduct.Remove(position);
            Program.context.SaveChanges();
            order.OrderProduct.Remove(position);
            MessageBox.Show($"Товар {productId} удален из заказа.", "Удаление товара",
                MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return true;
        }

        internal static bool UpdateOrder(Order order, DateTime newDate, string newStatus)
        {
            bool confirm = newStatus == Constant.Confirmed;
            if (confirm && !CanEditAndConfirmCart(order) || !confirm && !CanEdit(order))
            {
                return false;
            }

            if (confirm && !UserSession.User.IsAdmin() &&
                MessageBox.Show("Отмена заказа невозможна. Подтвердить заказ?", "Подтверждение заказа",
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK)
            {
                return false;
            }

            try
            {
                using (var transaction = Program.context.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    if (confirm)
                    {
                        OrderValidator.NotEmpty(order);
                        StockValidator.NonNegative(order);
                    }

                    order.Date = newDate;
                    order.Status = newStatus;
                    Program.context.SaveChanges();
                    ProductManager.RecalculateStock();
                    transaction.Commit();
                }

                if (newStatus == Constant.Cart)
                {
                    UserSession.CartUser = order.User;
                }

                MessageBox.Show("Заказ сохранен.", "Заказ сохранен.",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Изменение заказа", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
        }

        private static bool ConfirmRemoval()
        {
            return MessageBox.Show("Удалить безвозвратно?", "Удалить безвозвратно?",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK;
        }
    }
}
