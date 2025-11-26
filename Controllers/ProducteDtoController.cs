using lessoon1.Dto;
using lessoon1.Services;
using Microsoft.AspNetCore.Mvc;

namespace lessoon1.Controllers
{
    public class ProducteDtoController : Controller
    {
        private readonly ProdService _prodService = new();

        [HttpGet]
        [Route("GetProdDto")]
        public IActionResult GetProdDto()
        {
            return Ok(_prodService.GetProdDto());
        }

        [HttpGet]
        [Route("GetProdWithCategory")]
        public IActionResult GetProdWithCategory()
        {
            return Ok(_prodService.GetProdWithCategory());
        }

        [HttpPost("creatProducteDto")]
        public bool AddProductsDto([FromBody] CraeteProducteDto p)
        {
            return _prodService.AddProductsDto(p);
        }

    }
}
