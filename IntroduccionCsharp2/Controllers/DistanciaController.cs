using IntroduccionCsharp2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace IntroduccionCsharp2.Controllers
{
    public class DistanciaController : Controller
    {
     
        public ActionResult Index()
        {
            return View(new DistanciaPuntos());
        }

        
        
        public ActionResult Distanciaa(DistanciaPuntos dp)
        {

            dp.CalcularDistancia();
            return View(dp);
        }
    }
}