namespace Calculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void EscreverNumero(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            Visor.Text += btn.Text;
        }

        private void Apagar(object sender, EventArgs e)
        {
            Visor.Clear();
            valor01 = 0;
            valor02 = 0;
            resultado = 0;
            operacao = "";
        }

        private void Opera(object sender, EventArgs e)
        {

        }

        Double valor01 = 0, valor02 = 0, resultado = 0;
        string operacao = "";

        private void Divbtn_Click(object sender, EventArgs e)
        {
            valor01 = double.Parse(Visor.Text);
            operacao = "/";
            Visor.Clear();
        }

        private void Multbtn_Click(object sender, EventArgs e)
        {
            valor01 = double.Parse(Visor.Text);
            operacao = "X";
            Visor.Clear();
        }

        private void Subbtn_Click(object sender, EventArgs e)
        {
            valor01 = double.Parse(Visor.Text);
            operacao = "-";
            Visor.Clear();
        }

        private void Addbtn_Click(object sender, EventArgs e)
        {
            valor01 = double.Parse(Visor.Text);
            operacao = "+";
            Visor.Clear();
        }

        private void Resultbtn_Click(object sender, EventArgs e)
        {
            valor02 = double.Parse(Visor.Text);

            switch (operacao)
            {
                case "+":
                    resultado = valor01 + valor02;
                    break;
                case "-":
                    resultado = valor01 - valor02;
                    break;
                case "X":
                    resultado = valor01 * valor02;
                    break;
                case "/":
                    if (valor02 == 0)
                    {
                        MessageBox.Show("Não é possível dividir por zero!");
                    }
                    else
                    {
                        resultado = valor01 / valor02;
                    }
                    break;
            }

            Visor.Text = resultado.ToString();
            valor01 = resultado;
        }

        private void Virgulabtn_Click(object sender, EventArgs e)
        {
            if (!Visor.Text.Contains(","))
            {
                if (Visor.Text == "")
                {
                    Visor.Text = "0,";
                }
                else
                {
                    Visor.Text += ",";
                }
            }
        }

        private void DigitarNumeros(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) || e.KeyChar == ',' || e.KeyChar == '.')
            {
                if (e.KeyChar == '.')
                {
                    e.KeyChar = ',';
                }

                return;
            }

            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            e.Handled = true;
        }
    }
}
