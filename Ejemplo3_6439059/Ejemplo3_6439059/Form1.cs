using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejemplo3_6439059
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Asignar evento Enter al TextBox:
            txbNumero.KeyPress += txbNumero_KeyPress;
        }


        private void txbNumero_KeyPress_TextChanged(object sender, KeyPressEventArgs e)
        {
            {{
    if (e.KeyChar == (char)Keys.Enter)
    {
        listbArreglo.Items.Add(txbNumero.Text);
        txbNumero.Clear();
        e.Handled = true; // Evita el beep
    }
}
                if (e.KeyChar == (char)Keys.Enter)
                {
                    listbArreglo.Items.Add(txbNumero.Text);
                    txbNumero.Clear();
                    e.Handled = true; // Evita el beep
                }
            }
        }

        // ÚNICO BOTÓN PARA TODOS LOS CÁLCULOS
        private void btnCalcular_Click(object sender, KeyPressEventArgs e)
        {
            int mayorNegPar = -1000;
            int mayorPosPar = 0;
            double cantidadCeros = 0;
            double cantidadNumeros = listbArreglo.Items.Count;
            double sumaImparesPos = 0;
            double cantidadImparesPos = 0;

            foreach (var item in listbArreglo.Items)
            {
                int numero = int.Parse(item.ToString());

                // Mayor negativo par
                if (numero < 0 && numero % 2 == 0)
                {
                    if (numero > mayorNegPar)
                        mayorNegPar = numero;
                }

                // Porcentaje de ceros
                if (numero == 0)
                {
                    cantidadCeros++;
                }

                // Promedio de impares positivos
                if (numero > 0 && numero % 2 != 0)
                {
                    sumaImparesPos += numero;
                    cantidadImparesPos++;
                }

                // Mayor positivo par
                if (numero > 0 && numero % 2 == 0)
                {
                    if (numero > mayorPosPar)
                        mayorPosPar = numero;
                }
            }

            // Mostrar resultados

            // Resultado del mayor negativo par
            if (mayorNegPar == -1000)
                textBox1.Text = "No hay números negativos pares";
            else
                textBox1.Text = mayorNegPar.ToString();

            // Porcentaje de ceros
            double porcentaje = (cantidadCeros / cantidadNumeros) * 100;
            textBox2.Text = porcentaje.ToString("0.00") + "%";

            // Promedio impares positivos
            if (cantidadImparesPos > 0)
                textBox3.Text = (sumaImparesPos / cantidadImparesPos).ToString("0.00");
            else
                textBox3.Text = "No hay impares positivos";

            // Mayor positivo par
            textBox6.Text = mayorPosPar.ToString();
        }
    }
}
