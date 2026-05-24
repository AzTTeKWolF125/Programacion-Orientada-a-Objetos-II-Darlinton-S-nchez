using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora_Semana2_DarlintonSanchez
{
    public partial class Form1 : Form
    {
        double valor1 = 0;
        string operacion = "";
        bool nuevaOperacion = true;
        public Form1()
        {
            InitializeComponent();
        }
        private void AgregarNumero(string numero)
        {
            if (nuevaOperacion)
            {
                txtPantalla.Text = "";
                nuevaOperacion = false;
            }

            txtPantalla.Text += numero;
        }

        private void AsignarOperacion(string op)
        {
            valor1 = Convert.ToDouble(txtPantalla.Text);
            operacion = op;

            txtPantalla.Text += " " + op + " ";

            nuevaOperacion = false;
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            AgregarNumero("0");
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            AgregarNumero("1");
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            AgregarNumero("2");
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            AgregarNumero("3");
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            AgregarNumero("4");
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            AgregarNumero("5");
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            AgregarNumero("6");
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            AgregarNumero("7");
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            AgregarNumero("8");
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            AgregarNumero("9");
        }

        private void btnSuma_Click(object sender, EventArgs e)
        {
            AsignarOperacion("+");
        }

        private void btnResta_Click(object sender, EventArgs e)
        {
            AsignarOperacion("-");
        }

        private void btnMult_Click(object sender, EventArgs e)
        {
            AsignarOperacion("*");
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            AsignarOperacion("/");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = "";
            valor1 = 0;
            operacion = "";
            nuevaOperacion = true;
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            string[] partes = txtPantalla.Text.Split(' ');

            double valor2 = Convert.ToDouble(partes[2]);
            double resultado = 0;

            switch (operacion)
            {
                case "+":
                    resultado = valor1 + valor2;
                    break;

                case "-":
                    resultado = valor1 - valor2;
                    break;

                case "*":
                    resultado = valor1 * valor2;
                    break;

                case "/":
                    if (valor2 != 0)
                        resultado = valor1 / valor2;
                    else
                    {
                        txtPantalla.Text = "Error";
                        return;
                    }
                    break;
            }

            txtPantalla.Text = resultado.ToString();
            nuevaOperacion = true;
        }
    }
}