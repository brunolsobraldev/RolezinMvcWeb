using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RolezinWebMvc.Models;

namespace RolezinWebMvc.Controllers;

/// <summary>
/// O Controlador Principal (Home) que gerencia as páginas de entrada do Rolezin (Index, Sobre, etc).
/// Em C# (ASP.NET), os Controllers escutam o que você digita no navegador (ex: /Home/Index) e retornam a tela certa.
/// </summary>
public class HomeController : Controller
{
    // A variável "_context" guarda a conexão com o banco de dados do SQL Server.
    private readonly RolezinWebMvc.Models.Entities.RolezinDbContext _context;

    // Construtor: Quando o servidor inicia, ele injeta automaticamente o Banco de Dados aqui dentro.
    public HomeController(RolezinWebMvc.Models.Entities.RolezinDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Tela Inicial (O Feed e Mapa Principal).
    /// </summary>
    public IActionResult Index()
    {
        // Puxando os ÚLTIMOS 10 ROTEIROS do banco de dados para mostrar na Interface!
        // O "Include" funciona igual um JOIN no SQL: ele traz as informações que estão em outras tabelas.
        var roteiros = _context.RolePublicacaos
                               .Include(r => r.RoleItems) // Traz as Paradas (Items) daquele rolê
                                    .ThenInclude(i => i.IdEstabelecimentoNavigation) // Traz detalhes do bar/lugar de cada parada
                               .Include(r => r.IdPublicacaoNavigation) // Puxa os detalhes da publicação (Data, Curtidas)
                                    .ThenInclude(p => p.IdPerfilNavigation) // Puxa quem postou (Perfil)
                                         .ThenInclude(perfil => perfil.IdUsuarioNavigation) // Puxa o nome e foto do usuário 
                               .OrderByDescending(r => r.IdPublicacaoNavigation.DataPublicacao) // Ordena do mais Novo pro mais Velho
                               .Take(10) // Pega só os 10 mais recentes pra não travar o site
                               .ToList(); // Transforma o resultado numa "Lista"
                               
        // ViewBag é uma mochila mágica: Guarda variáveis aqui no C# pra gente poder usar lá no HTML (.cshtml)
        ViewBag.Roteiros = roteiros;

        // Renderiza e entrega a tela Views/Home/Index.cshtml pro navegador
        return View();
    }

    /// <summary>
    /// Tela "Sobre nós" (Página Institucional).
    /// </summary>
    public IActionResult About()
    {
        return View();
    }

    /// <summary>
    /// Tela de "Privacidade" (Regras e Termos).
    /// </summary>
    public IActionResult Privacy()
    {
        return View();
    }

    /// <summary>
    /// Tela de Erro Personalizada. Caso aconteça algum Crash (Tela Azul da Morte) no site, ele cai aqui.
    /// O Cache = 0 garante que a página de erro nunca fique salva na memória do navegador.
    /// </summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        // Envia pra tela de erro o "ID do Problema", pra facilitar o conserto depois.
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
