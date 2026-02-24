using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MinhaApiCrud.Data;
using MinhaApiCrud.Models;
using MinhaApiCrud.ViewModels;

namespace MinhaApiCrud.Services;

public class TarefaService
{
    private readonly AppDbContext _context;
    public TarefaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Tarefa> CriarTarefaAsync(EditorTarefaViewModel model)
    {
        var tarefaBase = new Tarefa
        {
            Title = model.Title,
            Description = model.Description,
            Done = model.Done
        };
        await _context.Tarefas.AddAsync(tarefaBase);
        await _context.SaveChangesAsync();
        
        return tarefaBase;
    }

    public async Task<List<Tarefa>> ObterTarefaAsync()
    {
        var tarefas = await _context.Tarefas.ToListAsync();
        return tarefas;
        
    }

    public async Task<Tarefa> ObterTarefaPeloIdAsync(int id)
    {
        var tarefa = await _context.Tarefas.FirstOrDefaultAsync(t => t.Id == id);
        return  tarefa;
    }
    
    public async Task<Tarefa> AtualizarItemPeloId(int id, EditorTarefaViewModel model)
    {
        var tarefa = await _context.Tarefas.FirstOrDefaultAsync(t => t.Id == id);
        
        if (tarefa == null)
            return null;
        
        tarefa.Title = model.Title;
        tarefa.Description = model.Description;
        
        _context.Tarefas.Update(tarefa);
        await _context.SaveChangesAsync();
        
        return  tarefa;
    }

    public async Task<Tarefa> RemoverItemPeloId(int id)
    {
        var item = await _context.Tarefas.FirstOrDefaultAsync(x=>x.Id == id);
        if (item == null)
            return null;
        _context.Remove(item);
        await _context.SaveChangesAsync();
        return item;
        
        
    }
}