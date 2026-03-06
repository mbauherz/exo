
using api.service;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("/[controller]")]
    public class apiController : ControllerBase
    {
        calcService c = new calcService();

        [HttpGet("hello")]
        public string Get()
        {
            return "Hello";
        }

        [Route("{nb1}/{nb2}")]
        [HttpGet("{nb1}/{nb2}")]
       
        public int GetCalc([FromRoute]string nb1, string nb2)
        {
            
            
            var n1 = int.Parse(nb1);
            var n2 = int.Parse(nb2);
            
            int result = c.Addition(n1, n2);

            
            return result;
        }

    }
}
