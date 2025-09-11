namespace Ejercicio1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String expresion = textBox1.Text;


            int cantNumeros = 0;
            for (int n =0; n < expresion.Length; n++)
            {
                if (char.IsNumber(expresion[n]))
                { 
                    cantNumeros++;
                }
            }

            if (cantNumeros == expresion.Length)
            {
                textBox2.Text = "Es valido";
                textBox1.Text="";
            }
            else 
            {
                textBox2.Text = "no es valido ";
            }

        }
    }
}
