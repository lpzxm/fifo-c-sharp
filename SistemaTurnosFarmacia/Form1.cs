using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaTurnosFarmacia
{
    public partial class Form1 : Form
    {
        ColaEnlazada cola = new ColaEnlazada();
        int contadorTurnos = 1;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese un nombre");
                return;
            }

            string turno = "T" + contadorTurnos.ToString("000");

            cola.Encolar(turno, txtNombre.Text);

            contadorTurnos++;
            txtNombre.Clear();

            panelDibujo.Invalidate();
        }

        private void btnAtender_Click(object sender, EventArgs e)
        {
            string atendido = cola.Desencolar();

            if (atendido == null)
            {
                MessageBox.Show("No hay clientes en la cola");
            }
            else
            {
                MessageBox.Show("Atendiendo a: " + atendido);
            }

            panelDibujo.Invalidate();
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            if (cola.EstaVacia())
            {
                MessageBox.Show("No hay clientes en espera");
            }
            else
            {
                MessageBox.Show(cola.MostrarTodos(), "Lista de Espera");
            }
        }

        private void panelDibujo_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Nodo actual = cola.ObtenerFrente();

            int x = 30;
            int y = 60;
            int ancho = 130;
            int alto = 60;

            Font fontTurno = new Font("Segoe UI", 9, FontStyle.Bold);
            Font fontNombre = new Font("Segoe UI", 9, FontStyle.Regular);

            if (cola.EstaVacia())
            {
                g.DrawString("No hay clientes en espera",
                             new Font("Segoe UI", 12, FontStyle.Italic),
                             Brushes.Gray,
                             200, 100);
            }

            while (actual != null)
            {
                // Fondo del rectángulo
                Brush fondo = Brushes.LightSkyBlue;

                g.FillRectangle(fondo, x, y, ancho, alto);

                // Borde grueso
                g.DrawRectangle(new Pen(Color.DarkBlue, 2), x, y, ancho, alto);

                // Texto centrado
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;

                Rectangle rectTurno = new Rectangle(x, y + 5, ancho, 20);
                Rectangle rectNombre = new Rectangle(x, y + 25, ancho, 30);

                g.DrawString(actual.Turno, fontTurno, Brushes.DarkBlue, rectTurno, sf);
                g.DrawString(actual.Nombre, fontNombre, Brushes.Black, rectNombre, sf);

                // Flecha profesional
                if (actual.Siguiente != null)
                {
                    Pen pen = new Pen(Color.Black, 2);
                    pen.EndCap = System.Drawing.Drawing2D.LineCap.ArrowAnchor;

                    g.DrawLine(pen, x + ancho, y + alto / 2,
                               x + ancho + 50, y + alto / 2);
                }

                x += 200;
                actual = actual.Siguiente;
            }
        }
    }
}
