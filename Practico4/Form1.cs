using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Windows.Forms.DataVisualization.Charting;

namespace Practico4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void TBChequearNro(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Block the character if it's not a digit, control character
            }
        }

        private void mensajeAdvertencia()
        {
            MessageBox.Show("Debes ingresar valores en ambas cajas", "Valores sin ingresar", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private bool checkTB()
        {
            return (string.IsNullOrWhiteSpace(TBDesde.Text) || string.IsNullOrWhiteSpace(TBHasta.Text));
        }
        private void nombreSerieChart(string nombre)
        {
            CHARTNumeros.Series[0].LegendText = nombre;
        }
        private void graficarCHART()
        {
            // Limpio cualquier gráfico anterior
            CHARTNumeros.Series.Clear();

            // Creo la serie
            Series serie = new Series("Numeros");
            serie.ChartType = SeriesChartType.Column; // Column = barras verticales
            serie.Color = System.Drawing.Color.SteelBlue;

            // Cargo los valores desde el ListBox
            foreach (var item in LBListaNumeros.Items)
            {
                int valor = Convert.ToInt32(item);
                serie.Points.Add(valor);
            }

            // Agrego la serie al Chart
            
            CHARTNumeros.Series.Add(serie);

            // Opcional: formato de ejes
            CHARTNumeros.ChartAreas[0].AxisX.Title = "Índice";
            CHARTNumeros.ChartAreas[0].AxisY.Title = "Valor";
        }

        private bool EsPrimo(int numero)
        {
            if (numero <= 1)
            {
                return false; // 0 y 1 no son primos
            }

            for (int i = 2; i <= Math.Sqrt(numero); i++) // solo hasta la raíz cuadrada
            {
                if (numero % i == 0)
                    return false; // tiene divisor, no es primo
            }

            return true; // si no encontró divisores, es primo
        }
        private void BTGenerarLista(object sender, EventArgs e)
        {
            if (checkTB())
            {
                mensajeAdvertencia();
                return;
            }
            else
            {
                int nroDesde = int.Parse(TBDesde.Text);
                int nroHasta = int.Parse(TBHasta.Text);

                LBListaNumeros.Items.Clear();

                while (nroDesde <= nroHasta)
                {
                    LBListaNumeros.Items.Add(nroDesde);
                    nroDesde++;
                }
                graficarCHART();
                nombreSerieChart("Serie\n de \nNumeros");
            }
        }

        private void BTGenerarListaPares(object sender, EventArgs e)
        {
            if (checkTB())
            {
                mensajeAdvertencia();
                return;
            }
            else
            {
                int nroDesde = int.Parse(TBDesde.Text);
                int nroHasta = int.Parse(TBHasta.Text);

                LBListaNumeros.Items.Clear();

                while (nroDesde <= nroHasta)
                {
                    if ((nroDesde % 2) == 0)
                    {
                        LBListaNumeros.Items.Add(nroDesde);
                    }
                    nroDesde++;
                }
                graficarCHART();
                nombreSerieChart("Serie \nde\n Numeros \nPares");
            }
        }

        private void BTgenerarListaImpares(object sender, EventArgs e)
        {
            if (checkTB())
            {
                mensajeAdvertencia();
                return;
            }
            else
            {
                int nroDesde = int.Parse(TBDesde.Text);
                int nroHasta = int.Parse(TBHasta.Text);

                LBListaNumeros.Items.Clear();

                while (nroDesde <= nroHasta)
                {
                    if ((nroDesde % 2) != 0)
                    {
                        LBListaNumeros.Items.Add(nroDesde);
                    }
                    nroDesde++;
                }
                graficarCHART();
                nombreSerieChart("Serie \nde \nNumeros\n Ímpares");
            }
        }

        private void BTGenerarListaPrimos(object sender, EventArgs e)
        {
            if (checkTB())
            {
                mensajeAdvertencia();
                return;
            }
            else
            {
                int nroDesde = int.Parse(TBDesde.Text);
                int nroHasta = int.Parse(TBHasta.Text);

                LBListaNumeros.Items.Clear();

                while (nroDesde <= nroHasta)
                {
                    if (EsPrimo(nroDesde))
                    {
                        LBListaNumeros.Items.Add(nroDesde);
                    }
                    nroDesde++;
                }

                graficarCHART();
                nombreSerieChart("Serie \nde\n Numeros\n Primos");
            }
        }
    }
}
