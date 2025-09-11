using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3.Models
{
    internal class Vehiculo : I  Comparable, IImportable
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
            Patente=patente;
        }

        public void AgregarMultas(Multa nuevo)
        {
            multas.Add(nuevo);
            ImporteTotal += nuevo.Importe;
        }
        
        public Multa VerMutlta(int idx)
        {
            if (idx>0 && ) { }

            return null;
        }

        public bool Importar(string xml)
        {
            return;
        }

        public int CompareTo(Vehiculo? other)
        {
            return Patente.CompareTo(other?.Patente);
        }

        public override string ToString()
        {
            return $"Patente:{Patente}-Importe Total: ${ImporteTotal}";
        }
    }
}
