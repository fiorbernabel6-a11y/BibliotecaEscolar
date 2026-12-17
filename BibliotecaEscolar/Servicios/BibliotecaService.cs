using BibliotecaEscolar.Modelos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaEscolar.Servicios
{
    public class BibliotecaService
    {
        // Colección principal de libros (físicos y digitales)
        private List<Libro> _libros;
        private readonly string _rutaArchivoRegistro;

        public BibliotecaService()
        {
            _libros = new List<Libro>();
            _rutaArchivoRegistro = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "registro_prestamos.txt");
            CargarDatosIniciales();
        }

        // Datos de ejemplo para probar la biblioteca al iniciar
        private void CargarDatosIniciales()
        {
            RegistrarLibro(new Libro("978-01", "Cien años de soledad", "Gabriel García Márquez"));
            RegistrarLibro(new Libro("978-02", "Don Quijote de la Mancha", "Miguel de Cervantes"));
            RegistrarLibro(new LibroDigital("978-03", "Fundamentos de C#", "John Sharp", "PDF", 8.5));
            RegistrarLibro(new LibroDigital("978-04", "Estructuras de Datos", "Luis Joyanes", "EPUB", 4.2));
        }

        // 1. Registrar un libro en la colección
        public void RegistrarLibro(Libro libro)
        {
            if (libro != null)
            {
                _libros.Add(libro);
            }
        }

        // 2. Listar todos los libros
        public List<Libro> ObtenerTodosLosLibros()
        {
            return _libros.ToList();
        }

        // 3. Buscar libros por título, autor o ISBN
        public List<Libro> BuscarLibros(string criterio)
        {
            if (string.IsNullOrWhiteSpace(criterio))
                return ObtenerTodosLosLibros();

            string filtro = criterio.Trim().ToLower();
            return _libros
                .Where(l => l.Titulo.ToLower().Contains(filtro) ||
                            l.Autor.ToLower().Contains(filtro) ||
                            l.ISBN.ToLower().Contains(filtro))
                .ToList();
        }

        // 4. Prestar un libro a un socio y registrar en archivo
        public bool PrestarLibro(Libro libro, Socio socio, out string mensaje)
        {
            if (libro == null || socio == null)
            {
                mensaje = "Debe seleccionar un libro y especificar un socio válido.";
                return false;
            }

            if (!libro.Disponible)
            {
                mensaje = $"El libro '{libro.Titulo}' ya se encuentra prestado.";
                return false;
            }

            if (socio.TienePrestamoActivo)
            {
                mensaje = $"El socio '{socio.Nombre}' ya tiene un préstamo activo ({socio.LibroPrestado}).";
                return false;
            }

            libro.Disponible = false;
            socio.RegistrarPrestamo(libro.Titulo);

            string registro = $"[{DateTime.Now:dd/MM/yyyy HH:mm}] PRÉSTAMO | Socio: {socio.Nombre} ({socio.Grado}) | Libro: {libro.Titulo} (ISBN: {libro.ISBN})";
            GuardarEnArchivo(registro);

            mensaje = $"Préstamo registrado con éxito para {socio.Nombre}.";
            return true;
        }

        // 5. Devolver un libro y registrar en archivo
        public bool DevolverLibro(Libro libro, Socio socio, out string mensaje)
        {
            if (libro == null)
            {
                mensaje = "Debe seleccionar un libro para devolver.";
                return false;
            }

            if (libro.Disponible)
            {
                mensaje = $"El libro '{libro.Titulo}' ya figura como disponible.";
                return false;
            }

            libro.Disponible = true;
            if (socio != null && socio.TienePrestamoActivo)
            {
                socio.RegistrarDevolucion();
            }

            string nombreSocio = socio != null ? socio.Nombre : "No especificado";
            string registro = $"[{DateTime.Now:dd/MM/yyyy HH:mm}] DEVOLUCIÓN | Socio: {nombreSocio} | Libro: {libro.Titulo} (ISBN: {libro.ISBN})";
            GuardarEnArchivo(registro);

            mensaje = $"El libro '{libro.Titulo}' fue devuelto correctamente.";
            return true;
        }

        // Método privado para guardar el historial en un archivo .txt
        private void GuardarEnArchivo(string linea)
        {
            try
            {
                File.AppendAllText(_rutaArchivoRegistro, linea + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al escribir en el registro: {ex.Message}");
            }
        }
    }
}

    
