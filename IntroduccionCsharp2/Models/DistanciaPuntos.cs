using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IntroduccionCsharp2.Models
{
    public class DistanciaPuntos
    {
        
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double X2 { get; set; }
        public double Y2 { get; set; }
        public double Distancia { get; set; }



        public void CalcularDistancia()
        {    
            double operacionX = Math.Pow((this.X2 - this.X1), 2);
            double operacionY = Math.Pow((this.Y2 - this.Y1), 2);
            this.Distancia = Math.Sqrt(operacionX + operacionY);
        }
    }
}