using System.ComponentModel.DataAnnotations.Schema;

namespace GerenciadorDeTarefas.Models
{
    [Table("tarefa")]
    public class Tarefa
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public DateTime Data_inicio { get; set; }
        public DateTime Data_fim { get; set; }
        public string Status { get; set; }

        // 🔹 NOVO (relacionamento)
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }

        public Tarefa(string nome, string descricao, DateTime data_inicio, string status)
        {
            Nome = nome;
            Descricao = descricao;
            Data_inicio = data_inicio;
            Data_fim = data_inicio;
            Status = status;
        }

        

    }
}
