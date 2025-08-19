using DbFirstInWebAPI.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DbFirstInWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly NorthwindContext _context;
        public CategoryController(NorthwindContext context)
        {
            _context = context;
        }
        // GET: api/<CategoryController>
        [HttpGet]
        public List<Customer> Get()
        {
            return _context.Customers.ToList();
        }

        // GET api/<CategoryController>/5
        [HttpGet("{id}")]
        public Customer Get(int id)
        {

            Customer c=_context.Customers.Find(id);
            return c;
        }

        // POST api/<CategoryController>
        [HttpPost]
        public void Post([FromBody] Customer value)
        {
            _context.Customers.Add(value);
            _context.SaveChanges();// save to database
        }

        // PUT api/<CategoryController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Customer value)
        {
            Customer c = _context.Customers.Find(id);
            c.CompanyName=value.CompanyName;
            c.ContactName = value.ContactName;
            c.ContactTitle = value.ContactTitle;
            c.City = value.City;
            c.Country = value.Country;
            c.Address = value.Address;
            c.Phone = value.Phone;
            _context.SaveChanges();

        }

        // DELETE api/<CategoryController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
