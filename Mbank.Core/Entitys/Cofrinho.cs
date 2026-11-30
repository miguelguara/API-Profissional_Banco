using Mbank.Core.Entitys;
using System;
using System.Collections.Generic;

namespace Mbank.Core.Entitys
{
    public class Cofrinho
    {
        public Cofrinho(string nome, decimal? meta, Guid carteiraId)
        {
            Id = Guid.NewGuid();
            Saldo = 0;
            Nome = nome;
            Meta = meta;
            CarteiraId = carteiraId;
        }

        public Cofrinho()
        {}
        public Guid Id { get; set; }

        public string Nome { get; set; } = null!;

        public decimal Saldo { get; set; }

        public decimal? Meta { get; set; }

        public Guid CarteiraId { get; set; }
    }
}
