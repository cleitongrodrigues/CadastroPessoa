using Microsoft.AspNetCore.Mvc;
using CadastroPessoa.Application.Interfaces;
using CadastroPessoa.Domain.Entities;

namespace CadastroPessoa.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CidadeController : ControllerBase
    {
        private readonly ICidadeService _cidadeService;

        public CidadeController(ICidadeService cidadeService)
        {
            _cidadeService = cidadeService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cidade>>> ObterTodas()
        {
            var cidades = await _cidadeService.ObterTodasAsync();
            return Ok(cidades);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Cidade>> ObterPorId(int id)
        {
            var cidade = await _cidadeService.ObterPorIdAsync(id);
            return cidade is null ? NotFound() : Ok(cidade);
        }

        [HttpPost]
        public async Task<ActionResult<Cidade>> Criar([FromBody] Cidade cidade)
        {
            try
            {
                var pessoaCriada = await _cidadeService.AdicionarAsync(cidade);
                return CreatedAtAction(nameof(ObterPorId), new { id = cidade.Id }, cidade);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Cidade>> Atualizar(int id, [FromBody] Cidade cidade)
        {
            cidade.Id = id;

            try
            {
                var atualizada = await _cidadeService.AtualizarAsync(cidade);
                return atualizada ? Ok(cidade) : NotFound();

            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Remover(int id)
        {
            try
            {
                var removida = await _cidadeService.RemoverAsync(id);
                return removida ? NoContent() : NotFound();

            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
