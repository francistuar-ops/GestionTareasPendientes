using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculadoraBien
{
    public partial class Form1 : Form
    {
        TextBox pantalla;
        double numero1 = 0;
        string operacion = "";
        bool nuevaOperacion = false;

        public Form1()
        {
            CrearCalculadora();
        }

        private void CrearCalculadora()
        {
            this.Text = "Calculadora";
            this.Size = new Size(350, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Panel pantalla
            Panel panelPantalla = new Panel();
            panelPantalla.Size = new Size(300, 70);
            panelPantalla.Location = new Point(15, 10);
            this.Controls.Add(panelPantalla);

            pantalla = new TextBox();
            pantalla.Size = new Size(290, 50);
            pantalla.Location = new Point(5, 10);
            pantalla.Font = new Font("Arial", 20);
            pantalla.Text = "0";
            pantalla.ReadOnly = true;
            pantalla.TextAlign = HorizontalAlignment.Right;
            panelPantalla.Controls.Add(pantalla);

            // Panel botones
            Panel panelBotones = new Panel();
            panelBotones.Size = new Size(300, 300);
            panelBotones.Location = new Point(15, 90);
            this.Controls.Add(panelBotones);

            string[] botones =
            {
                "7","8","9","/",
                "4","5","6","*",
                "1","2","3","-",
                "C","0","=","+"
            };

            int x = 0;
            int y = 0;

            foreach (string texto in botones)
            {
                Button btn = new Button();
                btn.Text = texto;
                btn.Size = new Size(65, 50);
                btn.Location = new Point(x, y);
                btn.Font = new Font("Arial", 14);

                btn.Click += Boton_Click;

                panelBotones.Controls.Add(btn);

                x += 70;

                if (x > 210)
                {
                    x = 0;
                    y += 55;
                }
            }
        }

        private void Boton_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            string valor = boton.Text;

            if (char.IsDigit(valor[0]))
            {
                if (pantalla.Text == "0" || nuevaOperacion)
                {
                    pantalla.Text = valor;
                    nuevaOperacion = false;
                }
                else
                {
                    pantalla.Text += valor;
                }
            }
            else if (valor == "C")
            {
                pantalla.Text = "0";
                numero1 = 0;
                operacion = "";
            }
            else if (valor == "=")
            {
                double numero2 = Convert.ToDouble(pantalla.Text);
                double resultado = 0;

                switch (operacion)
                {
                    case "+":
                        resultado = numero1 + numero2;
                        break;

                    case "-":
                        resultado = numero1 - numero2;
                        break;

                    case "*":
                        resultado = numero1 * numero2;
                        break;

                    case "/":
                        if (numero2 != 0)
                        {
                            resultado = numero1 / numero2;
                        }
                        else
                        {
                            MessageBox.Show("No se puede dividir por cero");
                            return;
                        }
                        break;
                }

                pantalla.Text = resultado.ToString();
            }
            else
            {
                numero1 = Convert.ToDouble(pantalla.Text);
                operacion = valor;
                nuevaOperacion = true;
            }
        }
    }
}