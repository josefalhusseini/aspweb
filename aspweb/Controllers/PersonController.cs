using aspweb.Data.Entities;
using aspweb.Data.Repos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace aspweb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {

        private readonly PersonRepo _repo;

        public PersonController()
        {
            _repo = new PersonRepo();
        }

        [HttpGet("{id}")]
        public IActionResult GetPerson(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid ID");
            }

            var person = _repo.GetPerson(id);
            return Ok(person);
        }
        

        [HttpPost]
        public IActionResult AddPerson(Person person)
        {
            if (person == null)
                return BadRequest("invalid person");

            _repo.AddPerson(person);

            return Created();
        }

    }
}
