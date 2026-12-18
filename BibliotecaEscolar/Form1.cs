using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using BibliotecaEscolar.Modelos;
using BibliotecaEscolar.Servicios;

namespace BibliotecaEscolar
{
    public partial class Form1 : Form
    {
        private BibliotecaService servicio = new BibliotecaService();
        private ListBox lstLibros = new ListBox();
        private TextBox txtBuscar = new TextBox();
        private TextBox txtSocio = new TextBox();
        private Label lblMensaje = new Label();
        private Socio socioActual;

        public Form1()
        {
            InitializeComponent();

            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 9F);

            Text = "Biblioteca Escolar";
            ClientSize = new Size(720, 460);

            Label lblBuscar = new Label { Text = "Buscar por título o autor:", Left = 20, Top = 20, Width = 200 };
            txtBuscar.Left = 20; txtBuscar.Top = 45; txtBuscar.Width = 300;

            Button btnBuscar = new Button { Text = "Buscar", Left = 330, Top = 43, Width = 90 };
            btnBuscar.Click += BtnBuscar_Click;

            Button btnTodos = new Button { Text = "Mostrar todos", Left = 430, Top = 43, Width = 120 };
            btnTodos.Click += (s, e) => MostrarLibros(servicio.ObtenerTodosLosLibros());

            lstLibros.Left = 20; lstLibros.Top = 85; lstLibros.Width = 680; lstLibros.Height = 220;

            Label lblSocio = new Label { Text = "Nombre del socio:", Left = 20, Top = 325, Width = 150 };
            txtSocio.Left = 20; txtSocio.Top = 350; txtSocio.Width = 300;
            txtSocio.Text = "Ana Pérez";

            Button btnPrestar = new Button { Text = "Prestar", Left = 340, Top = 348, Width = 100 };
            btnPrestar.Click += BtnPrestar_Click;

            Button btnDevolver = new Button { Text = "Devolver", Left = 450, Top = 348, Width = 100 };
            btnDevolver.Click += BtnDevolver_Click;

            lblMensaje.Left = 20; lblMensaje.Top = 395; lblMensaje.Width = 680; lblMensaje.Height = 40;

            Controls.Add(lblBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(btnBuscar);
            Controls.Add(btnTodos);
            Controls.Add(lstLibros);
            Controls.Add(lblSocio);
            Controls.Add(txtSocio);
            Controls.Add(btnPrestar);
            Controls.Add(btnDevolver);
            Controls.Add(lblMensaje);

            foreach (Control c in Controls)
            {
                if (c is Button) c.Height = 40;
                if (c is Label) { c.Width = 380; c.Height = 30; }
            }

            MostrarLibros(servicio.ObtenerTodosLosLibros());
        }

        private void MostrarLibros(List<Libro> libros)
        {
            lstLibros.Items.Clear();
            foreach (Libro libro in libros)
                lstLibros.Items.Add(libro);

            if (lstLibros.Items.Count > 0)
                lstLibros.SelectedIndex = 0;
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.Trim().ToLower();
            List<Libro> resultados = new List<Libro>();

            foreach (Libro libro in servicio.ObtenerTodosLosLibros())
            {
                if (libro.Titulo.ToLower().Contains(texto) ||
                    libro.Autor.ToLower().Contains(texto))
                    resultados.Add(libro);
            }

            MostrarLibros(resultados);
            lblMensaje.Text = resultados.Count + " libro(s) encontrado(s).";
        }

        private void BtnPrestar_Click(object sender, EventArgs e)
        {
            Libro libro = lstLibros.SelectedItem as Libro;
            if (libro == null) { lblMensaje.Text = "Selecciona un libro de la lista."; return; }
            if (string.IsNullOrWhiteSpace(txtSocio.Text)) { lblMensaje.Text = "Escribe el nombre del socio."; return; }

            bool estabaDisponible = libro.Disponible;
            socioActual = new Socio("S-01", txtSocio.Text.Trim(), "5to");

            string mensaje;
            servicio.PrestarLibro(libro, socioActual, out mensaje);
            lblMensaje.Text = mensaje;

            // Registro de préstamos en archivo, con fecha y socio
            if (estabaDisponible && !libro.Disponible)
            {
                string linea = DateTime.Now.ToString("yyyy-MM-dd HH:mm") +
                               " | Socio: " + txtSocio.Text.Trim() +
                               " | Libro: " + libro.Titulo +
                               " (" + libro.ISBN + ")" + Environment.NewLine;
                File.AppendAllText("prestamos.txt", linea);
            }

            MostrarLibros(servicio.ObtenerTodosLosLibros());
        }

        private void BtnDevolver_Click(object sender, EventArgs e)
        {
            Libro libro = lstLibros.SelectedItem as Libro;
            if (libro == null) { lblMensaje.Text = "Selecciona un libro de la lista."; return; }
            if (socioActual == null)
                socioActual = new Socio("S-01", txtSocio.Text.Trim(), "5to");

            string mensaje;
            servicio.DevolverLibro(libro, socioActual, out mensaje);
            lblMensaje.Text = mensaje;

            MostrarLibros(servicio.ObtenerTodosLosLibros());
        }
    }
}