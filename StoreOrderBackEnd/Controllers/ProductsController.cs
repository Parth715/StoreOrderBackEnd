using Microsoft.AspNetCore.Mvc;
using StoreOrderBackEnd.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace StoreOrderBackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly OrdersDBContext _db;

        public ProductsController(OrdersDBContext db)
        {
            _db = db;
        }
        // GET: api/<ProductsController>
        [HttpGet]
        public ActionResult<IEnumerable<Products>> Get()
        {
            return _db.Products.ToList();
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public ActionResult<Products> GetProduct(int id)
        {
            var product = _db.Products.Find(id);
            if (product == null) return NotFound();
            return product;
        }

        // POST api/<ProductsController>
        [HttpPost]
        public ActionResult<Products> PostProduct([FromBody] Products product)
        {
            _db.Products.Add(product);
            _db.SaveChanges();
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        // PUT api/<ProductsController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Products product)
        {
            if (id != product.Id) return BadRequest();
            var existing = _db.Products.Find(id);
            if (existing == null) return NotFound();

            existing.Name = product.Name;
            existing.Vendor = product.Vendor;
            existing.filepath = product.filepath;

            _db.SaveChanges();
            return NoContent();
        }

        // DELETE api/<ProductsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
