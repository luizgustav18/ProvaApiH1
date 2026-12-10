using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Service.Services;

namespace Uniaraxa.API.Controllers
{
    [ApiController]
    [Route("api/instrumentos")]
    public class InstrumentosController(IInstrumentosServices InstrumentosService) : ControllerBase
    {
        [HttpGet]
        public IActionResult Listar() => Ok(InstrumentosService.Listar());

        [HttpGet("{id:int}")]
        public IActionResult BuscarPorId(int id)
        {
            var instrumentos = InstrumentosService.BuscarPorId(id);
            return instrumentos is null ? InstrumentosNaoEncontrado(id) : Ok(instrumentos);
        }

        [HttpPost]
        public IActionResult Adicionar([FromBody] Instrumentos instrumentos)
        {

            InstrumentosService.Adicionar(instrumentos);
            return CreatedAtAction(nameof(BuscarPorId), new { id = instrumentos.Id }, instrumentos);

        }
        [HttpPut("{id:int}")]
        public IActionResult Atualizar(int id, [FromBody] Instrumentos instrumentos)
        {
                return InstrumentosService.Atualizar(id, instrumentos) ? NoContent() : InstrumentosNaoEncontrado(id);
            
        }

        [HttpDelete("{id:int}")]
        public IActionResult Excluir(int id) => InstrumentosService.Excluir(id) ? NoContent() : InstrumentosNaoEncontrado(id);

        [HttpGet("categoria/{categoria}")]
        public IActionResult BuscarPorGenero(string categoria) => Ok(InstrumentosService.BuscarPorCategoria(categoria));

        private NotFoundObjectResult InstrumentosNaoEncontrado(int id) =>
        NotFound($"Jogo com ID {id} não encontrado.");
    }
}