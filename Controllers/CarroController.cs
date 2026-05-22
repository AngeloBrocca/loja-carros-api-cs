using Microsoft.AspNetCore.Mvc;
using LojaCarrosApi.Models;
using LojaCarrosApi.Services;

namespace LojaCarrosApi.Controllers
{
    [ApiController]
    [Route("carros")]
    public class CarroController : ControllerBase
    {
        private readonly CarroService _service;

        public CarroController(CarroService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Carro>>> ListarTodos()
        {
            return Ok(await _service.ListarTodos());
        }

        [HttpGet("{placa}")]
        public async Task<ActionResult<Carro>> BuscarPorId(string placa)
        {
            var carro = await _service.BuscarPorId(placa);

            if (carro == null)
                return NotFound();

            return Ok(carro);
        }

        [HttpPost]
        public async Task<ActionResult<Carro>> Salvar(Carro carro)
        {
            var novoCarro = await _service.Salvar(carro);

            return Ok(novoCarro);
        }

        [HttpPut("{placa}")]
        public async Task<ActionResult<Carro>> Atualizar(
            string placa,
            Carro carro)
        {
            var atualizado = await _service.Atualizar(placa, carro);

            if (atualizado == null)
                return NotFound();

            return Ok(atualizado);
        }

        [HttpDelete("{placa}")]
        public async Task<ActionResult> Deletar(string placa)
        {
            var removido = await _service.Deletar(placa);

            if (!removido)
                return NotFound();

            return NoContent();
        }
    }
}