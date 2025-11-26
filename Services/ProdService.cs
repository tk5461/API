
using lessoon1.Dto;
using lessoon1.Models;

namespace lessoon1.Services
{
    public class ProdService
    {
        private readonly ProductRepository _repository = new();


        //public dynamic GetBookWithCategories()
        //{
        //    return _repository.GetProdWithCategories();
        //}
        public dynamic GetProd()
        {
            return _repository.GetProd();
        }
        public List<ProductDto> GetProdDto()
        {
            return _repository.GetProdDto();
        }
        public dynamic GetProdWithCategory()
        {
            return _repository.GetProdWithCategory();
        }        
        //public dynamic GetProdNotDelet()
        //{
        //    return _repository.GetProdNotDelet();
        //}
        public void AddProducts(List<Product> products)
        {
             _repository.AddProducts(products);
        }
        public dynamic DeleteProducte(int Id)
        {
             return _repository.DeleteProducte(Id);
        }

        public bool AddProductsDto(CraeteProducteDto product)
        {
            return _repository.AddProductsDto(product);
        }
        public void GetProdWithCategory(List<Product> products)
        {
            _repository.GetProdWithCategory();
        }
        public dynamic GetCategories()
        {
            return _repository.GetCategories();
        }      
        public dynamic GetUsers()
        {
            return _repository.GetUsers();
        }
        public int CreateProdWithPrice(CraeteProducteDto product)
        {
           return _repository.CreateProdWithPrice(product);
        }        
        public dynamic CreatNewUser(users user)
        {
            return _repository.CreatNewUser(user);
        }

    }
}

