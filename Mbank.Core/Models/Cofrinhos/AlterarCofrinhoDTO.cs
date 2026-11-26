using System;
using System.Collections.Generic;
using System.Text;

namespace Mbank.Core.Models.Cofrinhos
{
    public class AlterarCofrinhoDTO
    {
        public string Nome { get; set; } = null!;

        public decimal? Meta { get; set; }
    }
}
