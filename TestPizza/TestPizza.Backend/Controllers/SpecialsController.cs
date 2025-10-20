using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestPizza.Backend.Data;
using TestPizza.Backend.Model;

namespace TestPizza.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpecialsController : ControllerBase
    {
        private readonly ISpecials _special;
        public SpecialsController(ISpecials specials)
        {
            _special = specials;
        }
        [HttpGet]
        public async Task<ActionResult<List<PizzaSpecial>>> GetSpecials()
        {
            var specials = await _special.GetSpecials();
            return Ok(specials);
        }
    }
}
