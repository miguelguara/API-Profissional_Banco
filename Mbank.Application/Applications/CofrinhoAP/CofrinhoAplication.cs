using Mbank.Core.Entitys;
using Mbank.Core.Interfaces.Aplications.CofrinhosAP;
using Mbank.Core.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mbank.Application.Applications.CofrinhoAP
{
    public class CofrinhoAplication : ICofrinhoApp
    {

        private readonly IcarteiraRepository _carteiraRepository;

        private readonly IcofrinhoRepository _cofrinhoRepository;
        public CofrinhoAplication(IcofrinhoRepository cofrinhoRepository,IcarteiraRepository carteiraRepository)
        {
            _cofrinhoRepository = cofrinhoRepository;
            _carteiraRepository = carteiraRepository;
        }


        public async Task<bool> ExcluirCofrinho(Guid id)
        {
            var cofre = await _cofrinhoRepository.BuscarCofreporID(id);

            if (cofre != null)
            {
                var carteira = await _carteiraRepository.BuscarCarteiraporID(cofre.CarteiraId);
                if (cofre.Saldo > 0)
                {
                    carteira.Saldo += cofre.Saldo;
                    await _carteiraRepository.AlterarCarteira(carteira);
                    await _cofrinhoRepository.ExcluirCofre(id);

                }
            }
            else { return false; }

            return true;
        }
    }
}
