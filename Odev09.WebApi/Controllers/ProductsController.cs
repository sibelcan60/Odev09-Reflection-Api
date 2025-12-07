using Microsoft.AspNetCore.Mvc;
using Odev09.WebApi.Models;
using System.Collections.Generic;

namespace Odev09.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        static List<ProductDto> _list = new List<ProductDto>();

        [HttpGet]
        public IActionResult Get() => Ok(_list);

        [HttpPost]
        public IActionResult Post(ProductDto model)
        {
            model.Id = _list.Count + 1;
            _list.Add(model);
            return Ok(model);
        }

        [HttpGet("hata-test")] // Hata filtresini test etmek için
        public IActionResult Error() => throw new System.Exception("Patladı!");
    }
}