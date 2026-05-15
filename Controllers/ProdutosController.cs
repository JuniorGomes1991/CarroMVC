using Microsoft.AspNetCore.Mvc;
using Carro_MVC.Models; // Adicionado para facilitar o acesso aos modelos

namespace Carro_MVC.Controllers
{
    public class ProdutosController : Controller
    {
        // Este método responde pela URL raiz (http://localhost:5111/) 
        // e também por (http://localhost:5111/Produtos)
        public IActionResult Index()
        {
            // Corrigido: Agora criamos uma lista de 'Produto', exatamente o que a View espera
            var listaVazia = new List<Produto>();
            
            return View(listaVazia);
        }

        // GET: Produtos/Criar
        public IActionResult Criar()
        {
            return View();
        }
    }
}