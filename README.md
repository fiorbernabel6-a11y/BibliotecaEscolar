# Biblioteca Escolar

## Descripción
Aplicación de escritorio en C# con Windows Forms para gestionar los préstamos de una biblioteca escolar. Permite consultar los libros disponibles, registrar un préstamo a un socio y registrar la devolución. Un socio solo puede tener un préstamo activo a la vez. Incluye libros físicos y digitales.

## Estructura del proyecto
- Modelos: clases Libro, LibroDigital y Socio.
- Servicios: clase BibliotecaService con la lógica de préstamos y devoluciones.
- Pruebas: clase PruebasFuncionales con tres pruebas documentadas.

## Instrucciones para ejecutar
1. Abrir el archivo BibliotecaEscolar.slnx en Visual Studio.
2. Presionar F5 para compilar y ejecutar.
3. Seleccionar un libro de la lista.
4. Escribir el nombre y el grado del socio.
5. Presionar Prestar para registrar el préstamo.
6. Presionar Devolver para registrar la devolución.