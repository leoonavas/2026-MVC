using Microsoft.AspNetCore.Mvc;

namespace MVC2026;

public class ProdutosController : Controller
{
    private List<Produto> _listaProdutos = new List<Produto>();
    public ProdutosController()
    {
        _listaProdutos.Add(new Produto { Id = Guid.NewGuid(), Nome = "Chave de Fenda", Quantidade = 10 });

    }
    
    public IActionResult Index()
    {
        var produtos = _listaProdutos;
        return View(produtos);
    }
}
