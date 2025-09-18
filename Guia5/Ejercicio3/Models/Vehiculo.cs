using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Ejercicio3.Models
{
    public class Vehiculo : IComparable, IImportable
    {
        public string Patente { get; set; }
        public int CantidadMultas { get { return multas.Count; } }
        public double ImporteTotal { get; private set; }


        List<Multa> multas = new List<Multa>();


        public Vehiculo()
        {
        }


        public Vehiculo(string patente)
        {
            Patente = patente;
        }

        public void AgregarMultas(Multa nuevo)
        {
            multas.Add(nuevo);
            ImporteTotal += nuevo.Importe;
        }

        public Multa VerMutlta(int idx)
        {
            if (idx > 0 && idx < multas.Count) { return multas[idx]; }

            return null;
        }

        public bool Importar(string xml)
        {
            Regex regex = new Regex(@"[\s]*? <Patente>([\w\s]+?)</Patente[\s]*?>", RegexOptions.IgnoreCase);
            Match match = regex.Match(xml);


            if (match.Groups.Count != 2)
            {
                return false;
            }
            else
            { 
                Patente= match.Groups[1].Value;
            }
            Multa multa = new Multa();
            AgregarMultas(multa);
            if (((IImportable)multa).Importar(xml)== true )
            {
                ImporteTotal += multa.Importe;
                return true;

            }
            return false;

        }

        public int CompareTo(object obj )
        {
            //return Patente.CompareTo(other?.Patente);

            Vehiculo vehiculo  = obj as Vehiculo;

            if (vehiculo!=null)
            {
                return Patente.CompareTo(vehiculo.Patente);

            }
            return -1;



        }

        public override string ToString()
        {
            return $"Patente:{Patente}-Importe Total: ${ImporteTotal}";
        }
    }
}
