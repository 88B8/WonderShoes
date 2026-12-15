using System.ComponentModel.DataAnnotations;
using WonderShoes.AppModels;

namespace WonderShoes.Validators
{
    internal static class OrderValidator
    {
        internal static void NotEmpty(Order order)
        {
            if (order.OrderProduct.Count == 0)
            {
                throw new ValidationException("Нельзя подтвердить заказ без товарных позиций.");
            }
        }
    }
}
