using IntroduccionCsharp2.Models;
using IntroduccionCsharp2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace IntroduccionCsharp2.Controllers
{
    public class PruebaController : Controller
    {
        // GET: Prueba
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult Suma()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Suma(String x, String y, String r1)
        {

            int res = Convert.ToInt16(x) + Convert.ToInt16(y);

            ViewBag.Res=Convert.ToString(res);

            return View();
        }


        public ActionResult Calculos(OperasBas op)
        {
            op.Suma();
            return View(op);
        }


        public ActionResult MuestraPeliculas()
        {
            var PeliculaService = new PeliculaService();
            var model = PeliculaService.ObtenerPelicula();

            return View(model);
        }


    }
}