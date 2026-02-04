using GerenciadorDeTarefas.Application.Interfaces;
using GerenciadorDeTarefas.Application.DTOs;
using GerenciadorDeTarefas.Infraestrutura;
using GerenciadorDeTarefas.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GerenciadorDeTarefas.Application.Repositories
{
    public class TarefaRepository : ITarefaRepository
    {
        private readonly AppDbContext _context;

        public TarefaRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Tarefa tarefa)
        {
            _context.Tarefas.Add(tarefa);
            _context.SaveChanges();
        }

        public List<Tarefa> Listar(int id, DateTime hoje)
        {
            return _context.Tarefas
            .Where(t => t.UsuarioId == id && t.Data_inicio.Date == hoje)
            .ToList();
        }
        public Tarefa GetTarefa(int id)
        {
            var tarefa = _context.Tarefas.Find(id);
            return tarefa;
        }
        public Usuario GetUsuario(int id)
        {
            var usuario = _context.Usuarios.Find(id);
            return usuario;
        }
        public void Delete(Tarefa taf)
        {
            _context.Tarefas.Remove(taf);
            _context.SaveChanges();
        }
        public void UpdateUsuario(Usuario usuario)
        {
            _context.Update(usuario);
            _context.SaveChanges();
        }
        public void UpdateTarefa(Tarefa tarefa)
        {
            _context.Update(tarefa);
            _context.SaveChanges();
        }
        public List<Tarefa> CopiaTarefasDb()
        {
            return _context.Tarefas.ToList();
        }
    }
}
