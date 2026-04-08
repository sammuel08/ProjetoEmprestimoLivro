using CarrinhoCompra.Repository.Contract;
using Microsoft.AspNetCore.Mvc;
using CarrinhoCompra.Models;
using CarrinhoCompra.GerenciaArquivos;

namespace CarrinhoCompra.Controllers
{
    public class LivroController : Controller
    {
        private ILivroRepository _LivroRepository;

        public LivroController(ILivroRepository livroRepository)
        {
            _LivroRepository = livroRepository;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]

        public IActionResult Index( Livro livro, IFormFile file)
        {
            var Caminho = GerenciadorArquivo.CadastrarImagemProduto(file);

            livro.imagemLivro = Caminho;

            _LivroRepository.Cadastrar(livro);

            ViewBag.msg = "Cadastro realizado";

            return View();
        }

    }
}
