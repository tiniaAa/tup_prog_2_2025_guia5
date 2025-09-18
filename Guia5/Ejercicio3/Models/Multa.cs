using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Ejercicio3.Models
{
    public class Multa : IImportable
    {
        public double Importe;



        public bool Importar(string xmlss)
        {
            Regex regex = new Regex(@"[\s]*? <Multa>([\w\s]+?)</Multa[\s]*?>", RegexOptions.IgnoreCase);
            Match match  = regex.Match(xmlss);

            if (match.Groups.Count != 2) { return false; }
            else 
            { 
                Importe = Convert.ToDouble(match.Groups[1].Value);
                return true; 
            }
            return false;

        }

        public Multa()
        {

        }
        public Multa(double importe)
        {

        }

    }
}
