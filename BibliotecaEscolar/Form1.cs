using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BibliotecaEscolar.Modelos;
using BibliotecaEscolar.Servicios;

namespace BibliotecaEscolar
{
    public partial class Form1 : Form
    {
        private BibliotecaService _servicio;
        private Socio _socio;
        private List<Libro> _librosMostrados;

        private DataGridView dgvLibros;
        private TextBox txtBuscar;
        private TextBox txtNombre;
        private TextBox txtGrado;
        private Label lblEstado;

        public Form1()
        {
            InitializeComponent();
            _servicio = new BibliotecaService();
            ConstruirInterfaz();
            CargarLibros(_servicio.ObtenerTodosLosLibros());
        }

        private void ConstruirInterfaz()
        {
            Text = "Biblioteca Escolar";
            Size = new Size(850, 550);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblTitulo = new Label();
            lblTitulo.Text = "Biblioteca Escolar";
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.AutoSize = true;
            Controls.Add(lblTitulo);

            txtBuscar = new TextBox();
            txtBuscar.Location = new Point(20, 60);
            txtBuscar.Width = 300;
            Controls.Add(txtBuscar);

            Button btnBuscar = new Button();
            btnBuscar.Text = "Buscar";
            btnBuscar.Location = new Point(330, 58);
            btnBuscar.Click += BtnBuscar_Click;
            Controls.Add(btnBuscar);

            dgvLibros = new DataGridView();
            dgvLibros.Location = new Point(20, 95);
            dgvLibros.Size = new Size(790, 250);
            dgvLibros.ReadOnly = true;
            dgvLibros.AllowUserToAddRows = false;
            dgvLibros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Controls.Add(dgvLibros);

            Label lblNombre = new Label();
            lblNombre.Text = "Nombre del socio:";
            lblNombre.Location = new Point(20, 365);
            lblNombre.AutoSize = true;
            Controls.Add(lblNombre);

            txtNombre = new TextBox();
            txtNombre.Location = new Point(150, 362);
            txtNombre.Width = 200;
            Controls.Add(txtNombre);

            Label lblGrado = new Label();
            lblGrado.Text = "Grado:";
            lblGrado.Location = new Point(370, 365);
            lblGrado.AutoSize = true;
            Controls.Add(lblGrado);

            txtGrado = new TextBox();
            txtGrado.Location = new Point(425, 362);
            txtGrado.Width = 100;
            Controls.Add(txtGrado);

            Button btnPrestar = new Button();
            btnPrestar.Text = "Prestar";
            btnPrestar.Location = new Point(20, 405);
            btnPrestar.Size = new Size(120, 35);
            btnPrestar.Click += BtnPrestar_Click;
            Controls.Add(btnPrestar);

            Button btnDevolver = new Button();
            btnDevolver.Text = "Devolver";
            btnDevolver.Location = new Point(155, 405);
            btnDevolver.Size = new Size(120, 35);
            btnDevolver.Click += BtnDevolver_Click;
            Controls.Add(btnDevolver);

            lblEstado = new Label();
            lblEstado.Location = new Point(20, 455);
            lblEstado.AutoSize = true;
            Controls.Add(lblEstado);
        }

        private void CargarLibros(List<Libro> libros)
        {
            _librosMostrados = libros;
            dgvLibros.Rows.Clear();
            dgvLibros.Columns.Clear();
            dgvLibros.Columns.Add("ISBN", "ISBN");
            dgvLibros.Columns.Add("Titulo", "Título");
            dgvLibros.Columns.Add("Autor", "Autor");
            dgvLibros.Columns.Add("Tipo", "Tipo");
            dgvLibros.Columns.Add("Estado", "Estado");

            foreach (Libro libro in libros)
            {
                string tipo = libro is LibroDigital ? "Digital" : "Físico";
                string estado = libro.Disponible ? "Disponible" : "Prestado";
                dgvLibros.Rows.Add(libro.ISBN, libro.Titulo, libro.Autor, tipo, estado);
            }
        }

        private Libro LibroSeleccionado()
        {
            if (dgvLibros.CurrentRow == null) return null;
            int i = dgvLibros.CurrentRow.Index;
            if (i < 0 || i >= _librosMostrados.Count) return null;
            return _librosMostrados[i];
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            CargarLibros(_servicio.BuscarLibros(txtBuscar.Text));
        }

        private void BtnPrestar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Escribe el nombre del socio.");
                return;
            }

            if (_socio == null || _socio.Nombre != txtNombre.Text.Trim())
                _socio = new Socio("S-01", txtNombre.Text.Trim(), txtGrado.Text.Trim());

            string mensaje;
            _servicio.PrestarLibro(LibroSeleccionado(), _socio, out mensaje);
            lblEstado.Text = mensaje;
            CargarLibros(_servicio.ObtenerTodosLosLibros());
        }

        private void BtnDevolver_Click(object sender, EventArgs e)
        {
            string mensaje;
            _servicio.DevolverLibro(LibroSeleccionado(), _socio, out mensaje);
            lblEstado.Text = mensaje;
            CargarLibros(_servicio.ObtenerTodosLosLibros());
        }
    }
}