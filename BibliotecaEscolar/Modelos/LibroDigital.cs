using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaEscolar.Modelos
{
    public  class LibroDigital : Libro
    {
    private string _formato;
        private double _tamanoMB;

        public LibroDigital(string isbn, string titulo, string autor, string formato, double tamanoMB) : base(isbn, titulo, autor)
        {
            _formato = formato;
            _tamanoMB = tamanoMB;
        }
   public string Formato
        {
            get => _formato;
            set => _formato = string.IsNullOrWhiteSpace(value) ? ("PDF") : value.Trim();
        }
        public double TamanoMB
        {
            get => _tamanoMB;
            set => _tamanoMB = value < 0 ? 0: value;
        }
        public override string ObtenerDiscrepcion()
        {
            string estado = Disponible ? "Disponible" : "No disponible";
            return $"ISBN: {ISBN}, Título: {Titulo}, Autor: {Autor}, Formato: {_formato}, Tamaño: {_tamanoMB} MB, Disponible: {estado}";
        }
    }

}
