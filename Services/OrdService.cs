using lessoon1.Repository;

namespace lessoon1.Services
{
    public class OrdService
    {
        private readonly OrderRepository _repository = new();

        public dynamic GetOrders()
        {
            return _repository.GetOrders();
        }
    }

}
