using Microsoft.AspNetCore.Mvc;
using AnimalShop.API.Models;
using AnimalShop.API.Data;

namespace AnimalShop.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Category>> GetCategories()
        {
            return Ok(AnimalShopData.GetCategories());
        }
    }
}
