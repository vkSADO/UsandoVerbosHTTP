using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UsandoVerbosHTTP.Model;
using UsandoVerbosHTTP.Services;

namespace UsandoVerbosHTTP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        // Injeção de Dependencia
        // Primeira > criando o atributo 
        private IPersonSevices _personService;

        // Segundo > criando o construtor
        public PersonController(IPersonSevices personService)
        {
            _personService = personService;
        }

        //Criando verbo : GET = Pega as pessoas do "Banco"
        [HttpGet]
        public IActionResult FindAll()
        {
            return Ok(_personService.FindAll());
        }
        [HttpGet("{id}")]
        public IActionResult FindById(long id)
        {
            var person = _personService.FindById(id);
            if(person == null)
                return NotFound();
            return Ok(person);
        }

        //Criando verdo : POST = Cadastra uma pessoa no "Banco"
        [HttpPost]
        public IActionResult Create([FromBody] Person person)
        {
            var people = _personService.Create(person);
            if(people == null)
                return NotFound();
            return Ok(people);

        }

        //Criando verbo : PUT = Atualizar dados de pessoas no "Banco"
        [HttpPut]
        public IActionResult Update([FromBody] Person person)
        {
            var people = _personService.Update(person);
            if (people == null)
                return NotFound();
            return Ok(people);
        }

        //Criando verbo : DELETE = Apaga alguem do "Banco"
        [HttpDelete("{id}")]
        public IActionResult DeleteById(long id)
        {
            _personService.Delete(id);
            return NoContent();

        }
    }
}
