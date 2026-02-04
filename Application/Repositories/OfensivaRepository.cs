using GerenciadorDeTarefas.Application.Interfaces;
using GerenciadorDeTarefas.Infraestrutura;
using GerenciadorDeTarefas.Models;

namespace GerenciadorDeTarefas.Application.Repositories
{
    public class OfensivaRepository : IOfensivaRepository
    {
        private readonly AppDbContext _context;

        public OfensivaRepository(AppDbContext context)
        {
            _context = context;
        }

        public Usuario GetUsuario(int id)
        {
            var usuario = _context.Usuarios.Find(id);

            return usuario;
        }
        public List<Tarefa> CopiaTarefasDb()
        {
            return _context.Tarefas.ToList();
        }
        public void UpdateOfensiva(Usuario user)
        {
            _context.Usuarios.Update(user);
            _context.SaveChanges();
        }
    }
}
