using System.ComponentModel.DataAnnotations;
using System.Linq;
using WonderShoes.AppModels;

namespace WonderShoes.Validators
{
    internal static class StockValidator
    {
        internal static void NonNegative(Order cart, int productId, double size, int amount)
        {
            int stock = GetStock(productId, size);
            int cartAmount = cart.OrderProduct.Where(position =>
                position.ProductId == productId && position.Size == size).Sum(position => position.Amount) ?? 0;
            int requested = cartAmount + amount;

            if (requested > stock)
            {
                throw new ValidationException(
                    $"Вы заказываете {requested} с учетом товара в корзине. Это больше, чем есть на складе. Товарный запас {stock} шт.");
            }
        }

        internal static void NonNegative(Order order)
        {
            foreach (OrderProduct position in order.OrderProduct)
            {
                int stock = GetStock(position.ProductId, position.Size);
                if (stock < position.Amount.GetValueOrDefault())
                {
                    throw new ValidationException(
                        $"По товарной позиции {position.Product}, размер {position.Size} заказывается товара больше, чем есть на складе. На складе: {stock}");
                }
            }
        }

        private static int GetStock(int? productId, double? size)
        {
            return Program.context.ProductSize
                .Where(item => item.ProductId == productId && item.Size == size)
                .Select(item => item.Stock)
                .FirstOrDefault() ?? 0;
        }
    }
}
