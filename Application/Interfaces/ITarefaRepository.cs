using GerenciadorDeTarefas.Models;

namespace GerenciadorDeTarefas.Application.Interfaces
{
    public interface ITarefaRepository //Representa o acesso a dados / persistência
    {
        public void Add(Tarefa taf);
        public void UpdateUsuario(Usuario usuario);
        public void UpdateTarefa(Tarefa tarefa);
        public List<Tarefa> CopiaTarefasDb();
        public Usuario GetUsuario(int id);
        public void Delete(Tarefa taf);
        public List<Tarefa> Listar(int id, DateTime hoje);
        public Tarefa GetTarefa(int id);
    }
}
