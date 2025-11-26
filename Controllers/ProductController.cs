using lessoon1.Dto;
using lessoon1.Models;
using lessoon1.Services;
using Microsoft.AspNetCore.Mvc;

namespace lessoon1.Controllers
{
    [Route("api/[controller]")]
    [ApiController] 
    public class ProductController : Controller
    {

        private readonly ProdService _prodService = new();

        [HttpGet]
        [Route("GetProd")]
        public IActionResult GetProd()
        {
            return Ok(_prodService.GetProd());
        }

        [HttpDelete]
        public IActionResult DeleteProd(int id)
        {
            return Ok(_prodService.DeleteProducte(id));
        }

        [HttpPut]
        public IActionResult AddProducts([FromBody] List<Product> products)
        {
            _prodService.AddProducts(products);
            return Ok("succes");
        }

        [HttpPost]
        [Route("CreateProdWithPrice")]

        public IActionResult CreateBook([FromBody] CraeteProducteDto product)
        {
            try
            {
                int res = _prodService.CreateProdWithPrice(product);
                return Ok(res);
        }
            catch (Exception ex)
            {
                Console.WriteLine("failed Createproduct", ex);
                return BadRequest("user not create");
            }

        }
    }
}
