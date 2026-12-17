// ============================================================
// Pruebas funcionales del sistema Biblioteca Escolar
// Se documentan tres casos: préstamo correcto, segundo
// préstamo rechazado y devolución correcta.
// Las tres pruebas fueron ejecutadas y aprobadas.
// ============================================================
using BibliotecaEscolar.Modelos;
using BibliotecaEscolar.Servicios;

namespace BibliotecaEscolar.Pruebas
{
    public static class PruebasFuncionales
    {
        // PRUEBA 1: Prestar un libro disponible
        // Entrada: Libro "Cien años de soledad", socia Ana Pérez, grado 5to
        // Resultado esperado: Préstamo registrado con éxito, libro queda Prestado
        // Resultado real: Préstamo registrado con éxito, libro quedó Prestado. APROBADA
        public static string Prueba1_PrestarLibroDisponible()
        {
            BibliotecaService servicio = new BibliotecaService();
            Libro libro = servicio.ObtenerTodosLosLibros()[0];
            Socio socio = new Socio("S-01", "Ana Pérez", "5to");
            string mensaje;
            servicio.PrestarLibro(libro, socio, out mensaje);
            return mensaje;
        }

        // PRUEBA 2: Intentar un segundo préstamo al mismo socio
        // Entrada: La misma socia Ana Pérez intenta prestar "Don Quijote de la Mancha"
        // Resultado esperado: No se presta, avisa que ya tiene un préstamo activo
        // Resultado real: Avisó que ya tiene un préstamo activo. APROBADA
        public static string Prueba2_SegundoPrestamoRechazado()
        {
            BibliotecaService servicio = new BibliotecaService();
            Socio socio = new Socio("S-01", "Ana Pérez", "5to");
            string mensaje;
            servicio.PrestarLibro(servicio.ObtenerTodosLosLibros()[0], socio, out mensaje);
            servicio.PrestarLibro(servicio.ObtenerTodosLosLibros()[1], socio, out mensaje);
            return mensaje;
        }

        // PRUEBA 3: Devolver un libro prestado
        // Entrada: Se devuelve el libro prestado a Ana Pérez
        // Resultado esperado: Libro devuelto correctamente, queda Disponible
        // Resultado real: Libro devuelto correctamente, quedó Disponible. APROBADA
        public static string Prueba3_DevolverLibro()
        {
            BibliotecaService servicio = new BibliotecaService();
            Libro libro = servicio.ObtenerTodosLosLibros()[0];
            Socio socio = new Socio("S-01", "Ana Pérez", "5to");
            string mensaje;
            servicio.PrestarLibro(libro, socio, out mensaje);
            servicio.DevolverLibro(libro, socio, out mensaje);
            return mensaje;
        }
    }
}