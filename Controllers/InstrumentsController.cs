using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstrumentsController : ControllerBase
    {
        private readonly InstrumentRepository _repository = new();

        // GET: api/instruments
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_repository.Instruments);
        }

        // POST: api/instruments
        [HttpPost]
        public IActionResult AddInstrument([FromBody] string nuevo)
        {
            if (string.IsNullOrWhiteSpace(nuevo))
                return BadRequest("El nombre del instrumento no puede estar vacio.");

            _repository.Instruments.Add(nuevo);
            return Ok($"Instrumento agregado: {nuevo}");
        }

        // PUT: api/instruments/{index}
        [HttpPut("{index}")]
        public IActionResult UpdateInstrument(int index, [FromBody] string nuevo)
        {
            if (index < 0 || index >= _repository.Instruments.Count)
                return NotFound($"No existe ningun instrumento en la posicion {index}.");

            _repository.Instruments[index] = nuevo;
            return Ok($"Instrumento en la posicion {index} actualizado a: {nuevo}");
        }

        // DELETE: api/instruments/{index}
        [HttpDelete("{index}")]
        public IActionResult DeleteInstrument(int index)
        {
            if (index < 0 || index >= _repository.Instruments.Count)
                return NotFound($"No existe ningun instrumento en la posicion {index}.");

            var eliminado = _repository.Instruments[index];
            _repository.Instruments.RemoveAt(index);
            return Ok($"Instrumento eliminado: {eliminado}");
        }
    }
}