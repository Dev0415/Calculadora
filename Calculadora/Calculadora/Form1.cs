using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class Form1 : Form
    {
        //Lista para guardar el historial de operaciones
        private List<Opercion> historial = new List<Opercion>();
        public Form1()
        {
            InitializeComponent();
        }
        // Metodo para Sumar y Validar
        private bool ObtenerNumeros(out double n1, out double n2)
        {

            n1 = 0;
            n2 = 0;

            if (string.IsNullOrWhiteSpace(tbNumero1.Text) || string.IsNullOrWhiteSpace(tbNumero2.Text))
            {
                MessageBox.Show("Por favor ingrese ambos numeros", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            try
            {
                n1 = Convert.ToDouble(tbNumero1.Text);
                n2 = Convert.ToDouble(tbNumero2.Text);
                return true;
            }
            catch
            {
                MessageBox.Show("Por favor ingrese valores numericos validos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Metodo para Actualizar la barra de estado y dataGridView
        private void ActualizarEstado()
        {
            dvgHistorial.DataSource = null;
            dvgHistorial.DataSource = historial;
           lbEstado.Text = $"Operaciones Realizadas:" + historial.Count;
        }
        // Evento Click para el boton Sumar
        private void sumaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ObtenerNumeros(out double n1, out double n2))
            {
                double resultado = n1 + n2;
                lbResultado.Text = "Resultado: " + resultado;
                // Guardar en el historial
                historial.Add(new Opercion { Numero1 = n1, Numero2 = n2, Tipo = "Suma", Resultado = resultado });
                ActualizarEstado();
            }
        }
        private void restaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ObtenerNumeros(out double n1, out double n2))
            {
                double resultado = n1 - n2;
                lbResultado.Text = "Resultado: " + resultado;
                // Guardar en el historial
                historial.Add(new Opercion { numero1 = n1, numero2 = n2, tipo = "Resta", resultado = resultado });
                ActualizarEstado();
            }
        }
        private void multiplicacionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ObtenerNumeros(out double n1, out double n2))
            {
                double resultado = n1 * n2;
                lbResultado.Text = "Resultado: " + resultado;
                // Guardar en el historial
                historial.Add(new Opercion { numero1 = n1, numero2 = n2, tipo = "Multiplicacion", resultado = resultado });
                ActualizarEstado();
            }
        }
        private void divisionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ObtenerNumeros(out double n1, out double n2))
            {
                if (n2 == 0)
                {
                    MessageBox.Show("No se puede dividir entre cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                double resultado = n1 / n2;
                lbResultado.Text = "Resultado: " + resultado;
                // Guardar en el historial
                historial.Add(new Opercion { numero1 = n1, numero2 = n2, tipo = "Division", resultado = resultado });
                ActualizarEstado();
            }
        }
        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void tbNumero1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
