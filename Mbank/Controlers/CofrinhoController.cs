using Mbank.Core.Interfaces.Repositories;
using Mbank.Core.Models.Cofrinhos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mbank.Controlers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CofrinhoController : ControllerBase
    {
        private readonly IcofrinhoRepository _cofrinhoRepository;

        public CofrinhoController(IcofrinhoRepository cofrerepository)
        {
            _cofrinhoRepository = cofrerepository;
        }

        [HttpPost("cadastrarCofrinho")]
        public async Task<IActionResult>cadastrarCofre(CadastrarCofrinhoDTO cofre) 
        {
            var cofrinho = await _cofrinhoRepository.CriarCofrinho(cofre);
            if (cofrinho == null) return BadRequest();
            return Ok(cofrinho);
        }

        [HttpGet("listarTodososCofresdoCliente{id}")]
        public async Task<IActionResult> ListarCofresdoCliente(Guid id) 
        {
            var cofres = await _cofrinhoRepository.BuscarCofresdoCliente(id);
            if (cofres == null) return BadRequest();
            return Ok(cofres);
        }

        [HttpGet("BuscarCofreporID{id}")]
        public async Task<IActionResult>BuscarCofrePorID(Guid id) 
        {
            var cofre = _cofrinhoRepository.BuscarCofreporID(id);
            if (cofre == null) return BadRequest("Não há uma carteira nesse ID");
            return Ok(cofre);
        }

        [HttpPut("Alterarcofrinho{id}")]
        public async Task<IActionResult>AlterarCofre(Guid id, AlterarCofrinhoDTO altcofre) 
        {
            var cofre = _cofrinhoRepository.AlterarCofre(id, altcofre);
            if (cofre == null) return BadRequest();
            return Ok(cofre);
        }

        [HttpDelete("Excluircofrinho{id}")]
        public async Task<IActionResult>ExcluirCofre(Guid id) 
        {
            var resultado = await _cofrinhoRepository.ExcluirCofre(id);
            if (resultado == false) return BadRequest("Este cofre não existe");
            return Ok("Exclusão do cofre realizada com sucesso!");
        }


    }
}
