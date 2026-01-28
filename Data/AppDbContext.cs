using GerenciadorDeTarefas.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
namespace GerenciadorDeTarefas.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
       : base(options)
        {
        }

        public DbSet<Tarefa> Tarefas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        public Tarefa GetTarefa(int id)
        {

            return Tarefas.Find(id);
        }

        public List<Tarefa> GetListarTarefas(int usuarioId)
        {
            var hoje = DateTime.Now.Date;
            // O LINQ transforma isso em SQL eficiente
            return Tarefas
                .Where(t => t.UsuarioId == usuarioId && t.Data_inicio.Date == hoje)
                .ToList();
        }

        public void PutStatus(int id, string status)
        {
            var tarefa = GetTarefa(id);
            tarefa.Status = status;
            Tarefas.Update(tarefa);           
        }

        public void PutNome(int id, string nome)
        {
            var tarefa = GetTarefa(id);
            tarefa.Nome = nome;
            Tarefas.Update(tarefa);
        }

        public void PutDescricao(int id, string descricao)
        {
            var tarefa = GetTarefa(id);
            tarefa.Descricao = descricao;
            Tarefas.Update(tarefa);
        }

        public int GetOfensiva(int id)
        {
            var usuario = GetUsuario(id);
            if (usuario == null) return 0;

            DateTime ontem = DateTime.Now.Date.AddDays(-1);

            // Verifica se EXISTE ao menos uma tarefa finalizada ontem para ESTE usuário
            bool fezTarefaOntem = Tarefas.Any(t =>
                t.UsuarioId == id &&
                t.Status == "Finalizado" &&
                t.Data_fim.Date == ontem);

            if (fezTarefaOntem)
            {
                return usuario.Ofensiva;
            }

            // Se não fez ontem, mas a última conclusão foi HOJE, mantém a ofensiva
            if (usuario.UltimaDataConclusao.Date == DateTime.Now.Date)
            {
                return usuario.Ofensiva;
            }

            // Caso contrário, a ofensiva expirou
            usuario.Ofensiva = 0;
            Usuarios.Update(usuario);
            this.SaveChanges();
            return 0;
        }

        public Usuario GetUsuario(int id)
        {
            return Usuarios.Find(id);
        }

        public void PutConcluirTarefa(int id, DateTime horaTermino)
        {
            var tarefa = GetTarefa(id);
            var usuario = GetUsuario(tarefa.UsuarioId);
            if (horaTermino.Date.AddDays(-1) == usuario.UltimaDataConclusao.Date) usuario.Ofensiva++;
            usuario.UltimaDataConclusao = horaTermino; //atualizando sempre a hora da ultima tarefa concluida           

            Usuarios.Update(usuario);
            tarefa.Data_fim = horaTermino;
            tarefa.Status = "Finalizado";
            Tarefas.Update(tarefa);
        }

        public List<Tarefa> GetHistorico(DateTime inicio, DateTime fim, string status)
        {
            var tarefas = Tarefas;
            List<Tarefa> lista = new List<Tarefa>();
            var hora = DateTime.Now;
            foreach (Tarefa tarefa in tarefas)
            {
                if(tarefa.Status.ToUpper() == status.ToUpper() && tarefa.Data_inicio.Date >= inicio.Date && tarefa.Data_fim.Date <= fim.Date && tarefa.Status.ToUpper() == status.ToUpper())
                {
                    lista.Add(tarefa);
                }

            }
            return lista;
        }

       
    }
}
