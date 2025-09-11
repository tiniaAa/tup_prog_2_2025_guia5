using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3.Models
{
    public class Multa : IImportable
    {
        public double Importe;


        public override double ToString()
        {
            
        }

        bool IImportable.Importar(string xmlss)
        {
            
        }
        public Multa()
        {

        }
        public Multa(double importe)
        {

        }

    }
}
