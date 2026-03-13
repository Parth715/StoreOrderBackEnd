using Microsoft.AspNetCore.Mvc;
using StoreOrderBackEnd.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace StoreOrderBackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReceiptsController : ControllerBase
    {
        private readonly OrdersDBContext _dbContext;

        public ReceiptsController(OrdersDBContext context) 
        { 
            _dbContext = context;
        }

        // GET: api/<ReceiptsController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<ReceiptsController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ReceiptsController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<ReceiptsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ReceiptsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
