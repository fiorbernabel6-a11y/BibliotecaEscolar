using System;
using System.Collections.Generic;
using System.Text;
using System.Web;

namespace BibliotecaEscolar.Modelos
{
    public class Socio
    {
        private string _idSocio;
        private string _nombre;
        private string _grado;
        private bool _tieneprestamoActivo;
        private string _libroPrestado;
        public Socio(string idSocio, string nombre, string grado)
        {
            _idSocio = idSocio;
            _nombre = nombre;
            _grado = grado;
            _tieneprestamoActivo = false;
            _libroPrestado = "Ninguno";
     
        }
   public string IdSocio
        {
            get => _idSocio;
            set => _idSocio =  value;
        }
        public string Nombre
        {
            get => _nombre;
            set => _nombre =  value;
        }
        public string Grado
        {
            get => _grado;
            set => _grado =  value;
        }
        public bool TienePrestamoActivo
        {
            get => _tieneprestamoActivo;
            set => _tieneprestamoActivo = value;
        }
        public string LibroPrestado
        {
            get => _libroPrestado;
            set => _libroPrestado = value;
        }
public void RegistrarPrestamo(string titulolibro)
        {
            _tieneprestamoActivo = true;
            _libroPrestado = titulolibro;
        }
        public void RegistrarDevolucion()
        {
            _tieneprestamoActivo = false;
            _libroPrestado = "Ninguno";
        }
        public override string ToString()
        {
            string estadoPrestamo = _tieneprestamoActivo ? $"Tiene un préstamo activo del libro: {_libroPrestado}" : "No tiene préstamos activos";
            return $"ID Socio: {_idSocio}, Nombre: {_nombre}, Grado: {_grado}, Estado del préstamo: {estadoPrestamo}";
        }
    }
}
