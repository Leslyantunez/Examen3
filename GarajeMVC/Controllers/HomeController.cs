using System.Diagnostics;
using GarajeMVC.Models;
using Microsoft.AspNetCore.Mvc;



namespace GarajeMVC.Controllers
{
    public class HomeController : Controller
    {
       
            Garaje myGaraje = new Garaje(1, "Lesly Maria Antunez Oliva", 2, 3);

        public IActionResult Index()
        {
            Auto Auto1 = new Auto(1, "Toyota", "HAG 3034");
            Auto Auto2 = new Auto(2, "Ford", "HAZ 8990");
            Auto Auto3 = new Auto(2, "Hyundai", "ZAW 2019");

            myGaraje.ingresarAuto(Auto1);
            myGaraje.ingresarAuto(Auto2);
            myGaraje.ingresarAuto(Auto3);

            return View(myGaraje);
        }
        
      }
}
