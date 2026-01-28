using System.ComponentModel.DataAnnotations.Schema;

namespace GerenciadorDeTarefas.Models
{
    [Table("usuario")]
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Ofensiva { get; set; }
        public DateTime UltimaDataConclusao { get; set; }

    }
}
