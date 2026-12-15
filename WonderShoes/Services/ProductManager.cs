using System.Linq;
using WonderShoes.AppConstants;

namespace WonderShoes.Services
{
    internal static class ProductManager
    {
        internal static void RecalculateStock()
        {
            var sizes = Program.context.ProductSize.ToList();
            var sizesByProduct = sizes.ToDictionary(size => new { size.ProductId, size.Size });
            foreach (var size in sizes)
            {
                // Получаем актуальные значения, даже если этот размер уже загружен в контекст.
                Program.context.Entry(size).Reload();
                size.Stock = size.InitialStock;
            }

            var positions = Program.context.OrderProduct.AsNoTracking()
                .Where(position => position.Order.Status == Constant.Confirmed &&
                    position.Order.IdOrder > Constant.LastOrderInClosedPeriod)
                .ToList();

            foreach (var position in positions)
            {
                var size = sizesByProduct[new { position.ProductId, position.Size }];
                size.Stock = size.Stock.GetValueOrDefault() - position.Amount.GetValueOrDefault();
            }

            Program.context.SaveChanges();
        }
    }
}
