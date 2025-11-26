using lessoon1.Dto;
using lessoon1.Models;
using lessoon1.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace lessoon1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : Controller
    {
        private readonly ProdService _prodService = new();

        [HttpGet]
        [Route("GetUsers")]
        public IActionResult GetCategories()
        {
            return Ok(_prodService.GetUsers());
        }

        [HttpPost("CreateUser")]
        public bool CreateBook([FromBody] users user)
        {
            return _prodService.CreatNewUser(user);
        }

    }
}
