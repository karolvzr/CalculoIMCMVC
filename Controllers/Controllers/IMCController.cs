using Microsoft.AspNetCore.Mvc;

namespace CalculoIMCMVC.Controllers
{
    public class IMCController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(double peso, double altura)
        {
            double imc = peso / (altura * altura);

            string resultado;

            if (imc < 18.5)
                resultado = "Abaixo do peso";
            else if (imc < 24.9)
                resultado = "Peso normal";
            else if (imc < 29.9)
                resultado = "Sobrepeso";
            else
                resultado = "Obesidade";

            ViewBag.IMC = imc;
            ViewBag.Resultado = resultado;

            return View();
        }
    }
}