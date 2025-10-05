using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Net;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonaController : ControllerBase
    {

        // GET api/<PersonaController>/5
        [HttpGet("{id}")]
        public Cliente Get(int id, string nombre, string apellido, int edad, int dni, int idCliente, string telefono, string email)
        {
            Cliente cliente = new Cliente(nombre, apellido, edad, dni, idCliente, telefono, email);
            return cliente;
        }

        
    }
}
