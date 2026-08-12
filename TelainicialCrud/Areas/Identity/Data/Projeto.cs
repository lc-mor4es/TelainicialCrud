using System.ComponentModel.DataAnnotations;

namespace TelainicialCrud.Areas.Identity.Data
{
    public class Projeto
    {
        [Key]
        public int IDProjeto { get; set; }
        public  string NomeProjeto { get; set; }

        public string Descricao  { get; set; }

        public int Valor { get; set; }

        public DateTime DataInicio { get; set; }

        public  DateTime DataFinal { get; set; }
        public int QuantPessoas { get; set; }
    }
}
