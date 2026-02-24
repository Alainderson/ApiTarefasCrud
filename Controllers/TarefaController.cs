using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinhaApiCrud.Data;
using MinhaApiCrud.Models;
using MinhaApiCrud.Services;
using MinhaApiCrud.ViewModels;

namespace MinhaApiCrud.Controllers;

[ApiController]
public class TarefaController : ControllerBase
{
    private readonly AppDbContext _context;

    public TarefaController(AppDbContext context)
    {
        _context = context;
    }

    //VERBO GET => READ
    [HttpGet("v1/tarefas")]
    public async Task<IActionResult> GetAsync([FromServices] TarefaService _service)
    {
        try
        {
            var tarefas = await _service.ObterTarefaAsync();
            return Ok(new ResultViewModel<List<Tarefa>>(tarefas));
        }
        catch
        {
            return StatusCode(500, new ResultViewModel<List<Tarefa>>("Não foi possível encontrar nenhuma tarefa"));
        }
    }

    //VERBO POST => CREATE OK2
    [HttpPost("v1/tarefas")]
    public async Task<IActionResult> PostAsync(
        [FromServices] TarefaService _service,
        [FromBody] EditorTarefaViewModel tarefa
        )
    {
        
        try
        {
            var item = await _service.CriarTarefaAsync(tarefa);
            return Ok(new ResultViewModel<Tarefa>(item));
        }
        catch
        {
            return BadRequest(new ResultViewModel<Tarefa>("Não foi possível criar esta tarefa"));
        }
    }

    //VERBO GET => READ OK
    [HttpGet("v1/tarefas/{id:int}")]
    public async Task<IActionResult> GetByIdAsync(
        [FromRoute] int id,
        [FromServices] TarefaService _service
        )
    {
        try
        {
            var tarefa = await _service.ObterTarefaPeloIdAsync(id);
            if (tarefa == null)
                return NotFound(new ResultViewModel<Tarefa>("Nenhum item encontrado"));
            return Ok(new ResultViewModel<Tarefa>(tarefa));
        }
        catch
        {
            return NotFound(new ResultViewModel<Tarefa>("Não encontrei nenhuma tarefa"));
        }
    }

    //VERBO PUT => UPDATE OK
    [HttpPut("v1/tarefas/{id:int}")]
    public async Task<IActionResult> PutByIdAsync(
        [FromRoute] int id,
        [FromBody] EditorTarefaViewModel tarefa,
        [FromServices] TarefaService _service
    )
    {
        try
        {
            var item = await _service.AtualizarItemPeloId(id,tarefa);
            if (item == null)
                return BadRequest(new ResultViewModel<Tarefa>("Não encontrei uma tarefa para atualizar"));
            return Ok(new ResultViewModel<Tarefa>(item));
        }
        catch
        {
            return BadRequest(new ResultViewModel<Tarefa>("Não foi possível atualizar a tarefa"));
        }
    }

    //VERBO DELETE => DELETE OK
    [HttpDelete("v1/tarefas/{id:int}")]
    public async Task<IActionResult> DeleteAsync(
        [FromRoute] int id,
        [FromServices] TarefaService _service)
    {
        try
        {
            var item = await _service.RemoverItemPeloId(id);
            return Ok(new ResultViewModel<Tarefa>(item,"Deletado com sucesso"));
        }
        catch
        {
            return BadRequest(new ResultViewModel<Tarefa>( "Não foi possível deletar a tarefa"));
        }
    }
}