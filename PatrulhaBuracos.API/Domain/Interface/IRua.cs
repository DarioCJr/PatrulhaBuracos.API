using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PatrulhaBuracos.API.Domain.Interface
{
    public interface IRua
    {
        public string Nome { get; set; }
        public int IdBairro { get; set; }
    }
}
