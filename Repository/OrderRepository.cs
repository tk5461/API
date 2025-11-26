using lessoon1.Data;

namespace lessoon1.Repository
{
    public class OrderRepository
    {
        ProductsContext context = ProductsContextFactory.CreateContext();
        public dynamic GetOrders()
        {

            var ProdTags = context.orders.ToList();

            return ProdTags;
        }

    }
}
