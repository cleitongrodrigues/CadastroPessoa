using CadastroPessoa.Application.Interfaces;
using CadastroPessoa.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CadastroPessoa.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PessoasController : ControllerBase
{
    private readonly IPessoaService _pessoaService;

    public PessoasController(IPessoaService pessoaService)
    {
        _pessoaService = pessoaService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Pessoa>>> ObterTodas()
    {
        var pessoas = await _pessoaService.ObterTodasAsync();
        return Ok(pessoas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Pessoa>> ObterPorId(int id)
    {
        var pessoa = await _pessoaService.ObterPorIdAsync(id);
        return pessoa is null ? NotFound() : Ok(pessoa);
    }

    [HttpPost]
    public async Task<ActionResult<Pessoa>> Adicionar(Pessoa pessoa)
    {
        try
        {
            var pessoaCriada = await _pessoaService.AdicionarAsync(pessoa);
            return CreatedAtAction(nameof(ObterPorId), new { id = pessoaCriada.Id }, pessoaCriada);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, Pessoa pessoa)
    {
        pessoa.Id = id;

        try
        {
            var atualizada = await _pessoaService.AtualizarAsync(pessoa);
            return atualizada ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id)
    {
        try
        {
            var removida = await _pessoaService.RemoverAsync(id);
            return removida ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
