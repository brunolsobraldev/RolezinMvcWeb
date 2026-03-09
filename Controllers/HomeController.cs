using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RolezinWebMvc.Models;
using Microsoft.AspNetCore.Mvc;

namespace RolezinWebMvc.Controllers;

public class HomeController : Controller
{
    private readonly RolezinWebMvc.Models.Entities.RolezinDbContext _context;

    public HomeController(RolezinWebMvc.Models.Entities.RolezinDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        // Puxando os roteiros do banco de dados e enviando via ViewBag para o _Layout.cshtml
        var roteiros = _context.RolePublicacaos
                               .Include(r => r.RoleItems)
                                    .ThenInclude(i => i.IdEstabelecimentoNavigation)
                               .Include(r => r.IdPublicacaoNavigation)
                                    .ThenInclude(p => p.IdPerfilNavigation)
                                         .ThenInclude(perfil => perfil.IdUsuarioNavigation)
                               .OrderByDescending(r => r.IdPublicacaoNavigation.DataPublicacao)
                               .Take(10)
                               .ToList();
                               
        ViewBag.Roteiros = roteiros;
        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
