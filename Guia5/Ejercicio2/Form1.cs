using System.Text;

namespace Ejercicio2
{
    public partial class Form1 : Form
    {
        Random azar = new Random(); 
        public Form1()
        {
            InitializeComponent();
        }

        List<string> Nombres = new List<string>() { "Adriana"," Elizabet"," José", "María"," Ernesto"," Sebastian"," Julio", "Ester"," Ariel"," Betiana", "Silvina", "Ana", "Leandro", "Ayelen", "Daniela", "Miguel" };
        List<string> Apellidos = new List<string>() { "Hernandez"," Saavedra"," Acosta"," Jacob"," Heinze"," Fischer"," Campos" };
        private void button1_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            
            for (int n=0; n<100;n++)
            {
                int p=azar.Next(0,Apellidos.Count);
                int q = azar.Next(0,Nombres.Count);

                sb.AppendLine($"{Apellidos[p]} {Nombres[q]}");
            }
            listBox1.Items.AddRange(sb.ToString().Split('\n'));




        }
    }
}
