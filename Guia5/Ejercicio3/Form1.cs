using Ejercicio3.Models;
using System.Text.RegularExpressions;

namespace Ejercicio3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<Vehiculo> vehiculos = new List<Vehiculo>();

            #region Importar vehiculos y multas     
            #endregion
            Regex regex = new Regex(@"<Multa> [\s\S]*? <Multa>", RegexOptions.IgnoreCase);


            Match math = regex.Match(textBox1.Text);



            while (math.Success)
            {
                string Cadena = math.Value;

                Vehiculo nuevo = new Vehiculo();
                if (nuevo.Importar(Cadena))
                {
                    vehiculos.Sort();
                    int idx = vehiculos.BinarySearch(nuevo);
                    if (idx > -1)
                    {
                        for (int n = 0; n < nuevo.CantidadMultas; n++)
                            //vehiculos[idx].AgregarMultas(nuevo.VerMutlta(0));   
                            vehiculos[idx].AgregarMultas(nuevo.VerMutlta(n));
                    }
                    else
                    {
                        vehiculos.Add(nuevo);
                    }

                }

                math=math.NextMatch();
            }

            #region imprimir vehiculos 


            foreach (Vehiculo V in vehiculos)
            {
                listBox1.Items.Add(V);
            }
            #endregion

        }

        
    }
}
