using lessoon1.Services;
using Microsoft.AspNetCore.Mvc;

namespace lessoon1.Controllers
{
    public class OrderController : Controller
    {
        private readonly OrdService _ordService = new();

        [Route("api/[controller]")]

        [HttpGet]
        [Route("GetOrders")]
        public IActionResult GetOrders()
        {
            return Ok(_ordService.GetOrders());
        }

    }
}
