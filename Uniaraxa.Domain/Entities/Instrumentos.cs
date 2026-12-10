using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Uniaraxa.Domain.Entities
{
    public class Instrumentos
    {
        public int Id { get; set; }

        [Required]
        public string CodigoInstrumento { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;

        [Required]
        public int AnoFabricacao { get; set; }
        public decimal Valor { get; set; }

        public bool Dsiponivel = true;


    }
}
