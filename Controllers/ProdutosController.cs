using Microsoft.AspNetCore.Mvc;
using Carro_MVC.Models;

namespace Carro_MVC.Controllers
{
    public class ProdutosController : Controller
    {
        // Simulando a tabela de carros da foto na lista de produtos
        private static List<Produto> _produtos = new List<Produto>
        {
            new Produto { Id = 1, Nome = "Toyota Corolla", Modelo = "Sedan", Ano = 2022, Preco = 120000.00m, Comentario = "Carro confortável, econômico e confiável." },
            new Produto { Id = 2, Nome = "Honda Civic", Modelo = "Sedan esportivo", Ano = 2021, Preco = 135000.00m, Comentario = "Design moderno e ótimo desempenho." },
            new Produto { Id = 3, Nome = "Ford Mustang", Modelo = "Esportivo", Ano = 2023, Preco = 350000.00m, Comentario = "Potente e clássico muscle car americano." },
            new Produto { Id = 4, Nome = "Volkswagen Gol", Modelo = "Hatch", Ano = 2019, Preco = 55000.00m, Comentario = "Popular e econômico para o dia a dia." },
            new Produto { Id = 5, Nome = "Chevrolet Onix", Modelo = "Hatch", Ano = 2024, Preco = 85000.00m, Comentario = "Tecnológico e um dos mais vendidos do Brasil." }
        };

        // LISTAR
        public IActionResult Index()
        {
            return View(_produtos);
        }

        // CADASTRAR (GET)
        public IActionResult Criar()
        {
            return View();
        }

        // CADASTRAR (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Criar(Produto produto)
        {
            if (ModelState.IsValid)
            {
                produto.Id = _produtos.Count > 0 ? _produtos.Max(p => p.Id) + 1 : 1;
                produto.DataCadastro = DateTime.Now;
                _produtos.Add(produto);
                return RedirectToAction(nameof(Index));
            }
            return View(produto);
        }

        // DELETAR (POST)
        [HttpPost]
        public IActionResult Deletar(int id)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == id);
            if (produto != null)
            {
                _produtos.Remove(produto);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}