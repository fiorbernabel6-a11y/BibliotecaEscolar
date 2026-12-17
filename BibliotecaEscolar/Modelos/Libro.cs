using System;
using System.Collections.Generic;
using System.Text;
using System.Web;

namespace BibliotecaEscolar.Modelos
{
    public class Libro
    {
        private string _isbn;
        private string _titulo;
        private string _autor;
        private bool _disponible;

        public Libro(string isbn, string titulo, string autor)
        {
            _isbn = isbn;
            _titulo = titulo;
            _autor = autor;
            _disponible = true;
        }
        public string ISBN
        {
            get => _isbn;
            set => _isbn = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("ISBN cannot be null or empty.") : value;
        }
        public string Titulo
        {
            get => _titulo;
            set => _titulo = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Title cannot be null or empty.") : value;
        }
        public string Autor
        {
            get => _autor;
            set => _autor = string.IsNullOrWhiteSpace(value) ? "S/N" : value.Trim();
        }
        public string titulo
        {
            get => _titulo;
            set => _titulo = string.IsNullOrWhiteSpace(value) ? "sin título" : value;
        }
        public string autor
        {
            get => _autor;
            set => _autor = string.IsNullOrWhiteSpace(value) ? "Anonimo" : value.Trim();

        }
        public bool Disponible
        {
            get => _disponible;
            set => _disponible = value;
        }
        public virtual string ObtenerDiscrepcion()
        {
            string estado = _disponible ? "Disponible" : "No disponible";

            return $"ISBN: {_isbn}, Título: {_titulo}, Autor: {_autor}, Disponible: {_disponible}";
        }

        public override string ToString()
        {
            return ObtenerDiscrepcion();
        }
    }


    }
