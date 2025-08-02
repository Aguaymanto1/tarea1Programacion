using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using tarea1Programacion.Models;

namespace tarea1Programacion.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }
    public IActionResult RegistrarJugador(Jugador jugador)
    {
        if(ModelState.IsValid)
        {
            ViewData["mensaje2"] = "GRACIAS \"" +jugador.Nombre+ " POR HABERTE REGISTRADO A NUESTRO JUEGO VALORANT\" ESPEREMOS SALGAS PRONTO DE TU RANGO "+jugador.rango;
        }
        return View("Index");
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
