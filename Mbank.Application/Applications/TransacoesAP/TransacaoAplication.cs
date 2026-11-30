using Mbank.Core.Entitys;
using Mbank.Core.Interfaces.Aplications.TransacoesAP;
using Mbank.Core.Interfaces.Repositories;
using Mbank.Core.Models.Transacoes;

namespace Mbank.Application.Applications.TransacoesAP
{
    public class TransacaoAplication : ItransacaoApp
    {

        private readonly ItransacaoRepository _transacaoRepository;
        private readonly IcofrinhoRepository _cofrinhoRepository;
        private readonly IcarteiraRepository _carteiraRepository;

        public TransacaoAplication(ItransacaoRepository itransacaoRepository, IcarteiraRepository carteiraRepository, IcofrinhoRepository icofrinhoRepository)
        {
            _transacaoRepository = itransacaoRepository;
            _carteiraRepository = carteiraRepository;
            _cofrinhoRepository = icofrinhoRepository;
        }
         public async Task<Guid?> RealizarTransacao(TransacaoDepositoDTO trasacao)
        {

            Transacao t;
            Carteira carteira;
            Cofrinho cofre = new Cofrinho();
            if(trasacao.Tipo == Core.Enums.EtipoTransacao.GuardarEmCofrinho || trasacao.Tipo == Core.Enums.EtipoTransacao.GuardarEmCofrinho) 
            {
                t = new Transacao(trasacao.Tipo, trasacao.Valor, trasacao.Descricao, trasacao.CarteiraId,trasacao.CofrinhoId);
                cofre = await _cofrinhoRepository.BuscarCofreporID(trasacao.CofrinhoId);
            }
            else 
            {
                t = new Transacao(trasacao.Tipo, trasacao.Valor, trasacao.Descricao, trasacao.CarteiraId);
            }
           
             carteira = await _carteiraRepository.BuscarCarteiraporID(trasacao.CarteiraId);

            //o valor deve ser positivo.
            if (trasacao.Valor <= 0)
            {
                throw new ArgumentException(
                    "O valor da transação deve ser maior que zero.");
            }

            // Verifica se a carteira existe.
            if (carteira is null)
            {
                throw new KeyNotFoundException(
                    "Carteira não encontrada.");
            }

            switch (trasacao.Tipo) 
            {
                //implementação da regras de negovio
                case Core.Enums.EtipoTransacao.Deposito:   
                    carteira.Saldo += t.Valor;
                    t.SaldoResultante = carteira.Saldo;
                    break;

                case Core.Enums.EtipoTransacao.Saque:
                    if(carteira.Saldo < trasacao.Valor) 
                    {
                     return null;
                    }
                    carteira.Saldo -= t.Valor;
                    t.SaldoResultante = carteira.Saldo;
                    break;

                case Core.Enums.EtipoTransacao.GuardarEmCofrinho:
                    if (carteira.Saldo < trasacao.Valor)
                    {
                        return null;
                    }
                    carteira.Saldo -= t.Valor;
                    cofre.Saldo += t.Valor;
                    t.SaldoResultante = carteira.Saldo;
                    await _cofrinhoRepository.AtualizarCofre(cofre);
                    break;

                case Core.Enums.EtipoTransacao.RetirardoCofrinho:
                    if (cofre.Saldo < trasacao.Valor)
                    {
                        return null;
                    }
                    cofre.Saldo -= t.Valor;
                    carteira.Saldo += t.Valor;
                    t.SaldoResultante = carteira.Saldo;
                    await _cofrinhoRepository.AtualizarCofre(cofre);
                    break;

            }
            await _carteiraRepository.AlterarCarteira(carteira);
            await _transacaoRepository.CadastrarTransacao(t);
            return t.Id;
        }

        public async Task<Guid?> RealizarTransferencia(TransacaoTransferenciaDTO transacao)
        {
            var t = new Transacao(Core.Enums.EtipoTransacao.Transferencia, transacao.Valor, transacao.Descricao, transacao.CarteiraId);
            var carteiraRemetente = await _carteiraRepository.BuscarCarteiraporID(transacao.CarteiraId);
            var carteiraDestinatario = await _carteiraRepository.BuscarCarteiraporID(transacao.CarteiraRecepitorId);

            if (carteiraRemetente.Saldo < t.Valor) return null;
            else 
            {
                carteiraRemetente.Saldo -= t.Valor;
                t.SaldoResultante = carteiraRemetente.Saldo;
                carteiraDestinatario.Saldo += t.Valor;
                await _carteiraRepository.AlterarCarteira(carteiraDestinatario);
                await _carteiraRepository.AlterarCarteira(carteiraRemetente);
            }

            await _transacaoRepository.CadastrarTransacao(t);

            return t.Id;
        }
    }
}
