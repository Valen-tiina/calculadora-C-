using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculadora2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        

        private void Btn1_click(object sender, EventArgs e)
        {
            if (signo.Text == "")
            {
                num1.Text += btn1.Text;
            }
            else
            {
                num2.Text += btn1.Text;
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Btn2_Click(object sender, EventArgs e)
        {
            if (signo.Text == "")
            {
                num1.Text += btn2.Text;
            }
            else
            {
                num2.Text += btn2.Text;
            }
        }

        private void Btn3_Click(object sender, EventArgs e)
        {
            if (signo.Text == "")
            {
                num1.Text += btn3.Text;
            }
            else
            {
                num2.Text += btn3.Text;
            }
        }

        private void Btn4_Click(object sender, EventArgs e)
        {
            if (signo.Text == "")
            {
                num1.Text += btn4.Text;
            }
            else
            {
                num2.Text += btn4.Text;
            }
        }

        private void Btn5_Click(object sender, EventArgs e)
        {
            if (signo.Text == "")
            {
                num1.Text += btn5.Text;
            }
            else
            {
                num2.Text += btn5.Text;
            }
        }

        private void Btn6_Click(object sender, EventArgs e)
        {
            if (signo.Text == "")
            {
                num1.Text += btn6.Text;
            }
            else
            {
                num2.Text += btn6.Text;
            }
        }

        private void Btn7_Click(object sender, EventArgs e)
        {
            if (signo.Text == "")
            {
                num1.Text += btn7.Text;
            }
            else
            {
                num2.Text += btn7.Text;
            }
        }

        private void Btn8_Click(object sender, EventArgs e)
        {
            if (signo.Text == "")
            {
                num1.Text += btn8.Text;
            }
            else
            {
                num2.Text += btn8.Text;
            }
        }

        private void Btn9_Click(object sender, EventArgs e)
        {
            if (signo.Text == "")
            {
                num1.Text += btn9.Text;
            }
            else
            {
                num2.Text += btn9.Text;
            }
        }

        private void Btn0_Click(object sender, EventArgs e)
        {
            if (signo.Text == "")
            {
                num1.Text += btn0.Text;             
            }
            else
            {
                num2.Text += btn0.Text;
            }

        }

        private void BtnBorrar_Click(object sender, EventArgs e)
        {
            num1.Text = "";
            num2.Text = "";
            signo.Text = "";
            resultado.Text = "";

        }

        private void BtnIgual_Click(object sender, EventArgs e)
        {
            switch (signo.Text)
            {
                case "+": Sumar();
                    break;
                case "-": Restar();
                    break;
                case "*": Multiplicar();
                    break;
                case "/": Dividir();
                    break;
            }

        }

        private void BtnMas_Click(object sender, EventArgs e)
        {
            signo.Text = "+";
        }

        private void BtnMenos_Click(object sender, EventArgs e)
        {
            signo.Text = "-";
        }

        private void BtnMulti_Click(object sender, EventArgs e)
        {
            signo.Text = "*";
        }

        private void BtnDivi_Click(object sender, EventArgs e)
        {
            signo.Text = "/";
        }

        private void Sumar()
        {
                double n1 = Convert.ToDouble(num1.Text);
                double n2 = Convert.ToDouble(num2.Text);
                double res = n1 + n2;
                resultado.Text = res.ToString();
            }
         private void Restar()
        {
            double n1 = Convert.ToDouble(num1.Text);
            double n2 = Convert.ToDouble(num2.Text);
            double res = n1 - n2;
            resultado.Text = res.ToString();
        } 
        private void Multiplicar()
        {
            double n1 = Convert.ToDouble(num1.Text);
            double n2 = Convert.ToDouble(num2.Text);
            double res = n1 * n2;
            resultado.Text = res.ToString();
        }
        private void Dividir()
        {
            double n1 = Convert.ToDouble(num1.Text);
            double n2 = Convert.ToDouble(num2.Text);
            if (n2 != 0)
            {
                double res = n1 / n2;
                resultado.Text = res.ToString();
            }
            else
            {
                resultado.Text = "Error";
            }
        }
    }
}
