using GerenciadorDeTarefas.Models;

namespace GerenciadorDeTarefas.Application.Interfaces
{
    public interface IOfensivaRepository
    {
        public Usuario GetUsuario(int id);
        public List<Tarefa> CopiaTarefasDb();
        public void UpdateOfensiva(Usuario user);
    }
}
