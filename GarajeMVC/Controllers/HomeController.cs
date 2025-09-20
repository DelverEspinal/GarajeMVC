using System.Diagnostics;
using GarajeMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace GarajeMVC.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()

        {

            //Este es el garaje instanciado
            Garage miGaraJe = new Garage(1, "Delver Alejandro Varela Espinal", 10, 0);



            //Aqui agregamos los 3 autos
            miGaraJe.IngresarAuto(new Auto(1, "Toyota", "HND-7777"));
            miGaraJe.IngresarAuto(new Auto(2, "Ferrari", "HND-9999"));
            miGaraJe.IngresarAuto(new Auto(3, "Mercedes", "HND-2222"));


            return View(miGaraJe);
        }

        
    }
}
