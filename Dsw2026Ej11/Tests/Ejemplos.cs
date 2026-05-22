using System;
using System.Collections.Generic;
using Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Tests
{
    internal class Ejemplos
    {
        public static void EjemploList()
        {
            CasoList casoList = new CasoList();

            Alumno a1 = new Alumno { Id = 1, Nombre = "Iara Medina", Promedio = 9.5 };
            Alumno a2 = new Alumno { Id = 2, Nombre = "Juan Perez", Promedio = 7.2 };
            Alumno a3 = new Alumno { Id = 3, Nombre = "Maria Gomez", Promedio = 8.8 };

            casoList.AgregarAlumno(a1);
            casoList.AgregarAlumno(a2);
            casoList.AgregarAlumno(a3);

            Console.WriteLine("--- Lista Inicial ---");
            foreach (var a in casoList.ObtenerAlumnos())
            {
                Console.WriteLine($"ID: {a.Id} - Nombre: {a.Nombre} - Promedio: {a.Promedio}");
            }

            Console.WriteLine("\n--- Buscando alumno existente ('Iara Medina') ---");
            var encontrado = casoList.BuscarPorNombre("Iara Medina");
            if (encontrado != null)
            {
                Console.WriteLine($"Encontrado: {encontrado.Nombre} (Promedio: {encontrado.Promedio})");
            }

            Console.WriteLine("\n--- Buscando alumno inexistente ('Carlos') ---");
            var noEncontrado = casoList.BuscarPorNombre("Carlos");
            if (noEncontrado == null)
            {
                Console.WriteLine("No existe");
            }

            Console.WriteLine("\n--- Eliminando a Juan Perez ---");
            casoList.EliminarAlumno(a2);
            foreach (var a in casoList.ObtenerAlumnos())
            {
                Console.WriteLine($"Nombre: {a.Nombre}");
            }

            Console.WriteLine("\n--- Eliminando el primer elemento de la lista ---");
            casoList.EliminarEnPosicion(0);
            foreach (var a in casoList.ObtenerAlumnos())
            {
                Console.WriteLine($"Nombre: {a.Nombre}");
            }
        }
        public static void EjemploDictionary()
        {
            CasoDictionary casoDict = new CasoDictionary();

            Alumno a1 = new Alumno { Id = 101, Nombre = "Ana Lopez", Promedio = 6.5 };
            Alumno a2 = new Alumno { Id = 102, Nombre = "Pedro Diaz", Promedio = 8.0 };
            Alumno a3 = new Alumno { Id = 103, Nombre = "Lucia Sosa", Promedio = 9.0 };

            casoDict.AgregarAlumno(a1);
            casoDict.AgregarAlumno(a2);
            casoDict.AgregarAlumno(a3);

            Console.WriteLine("\n--- Diccionario Inicial ---");
            foreach (var par in casoDict.ObtenerDiccionario())
            {
                Console.WriteLine($"Clave Legajo: {par.Key} - Alumno: {par.Value.Nombre}");
            }

            Console.WriteLine("\n--- Buscando Legajo 102 ---");
            var buscado = casoDict.BuscarPorId(102);
            if (buscado != null)
            {
                Console.WriteLine($"Encontrado por clave: {buscado.Nombre}");
            }

            Console.WriteLine("\n--- Buscando Legajo 999 (Inexistente) ---");
            var inexistente = casoDict.BuscarPorId(999);
            if (inexistente == null)
            {
                Console.WriteLine("No existe");
            }

            Console.WriteLine("\n--- Eliminando Legajo 101 ---");
            casoDict.EliminarPorId(101);
            foreach (var par in casoDict.ObtenerDiccionario())
            {
                Console.WriteLine($"Clave Legajo: {par.Key} - Alumno: {par.Value.Nombre}");
            }
        }

        public static void EjemploLinq()
        {
            CasoLinq casoLinq = new CasoLinq();
            List<Libro> listaLibros = Libro.CrearLista();
            Console.WriteLine("\n=== RESULTADOS DE LINQ ===");

            var primero = casoLinq.GetPrimero(listaLibros);
            Console.WriteLine($"1. Primer libro: {primero?.Titulo}");

            var ultimo = casoLinq.GetUltimo(listaLibros);
            Console.WriteLine($"2. Último libro: {ultimo?.Titulo}");

            decimal totalPrecios = casoLinq.GetTotalPrecios(listaLibros);
            Console.WriteLine($"3. Total de precios de libros: {totalPrecios:C}");

            double promedioPrecios = casoLinq.GetPromedioPrecios(listaLibros);
            Console.WriteLine($"4. Promedio de precios: {promedioPrecios:C}");

            var librosIdMayor15 = casoLinq.GetListById(listaLibros);
            Console.WriteLine($"5. Cantidad de libros con ID > 15: {librosIdMayor15.Count}");

            var librosFormateados = casoLinq.GetLibros(listaLibros);
            Console.WriteLine("6. Muestra de libros formateados (primeros 3):");
            for (int i = 0; i < Math.Min(3, librosFormateados.Count); i++)
            {
                Console.WriteLine($"   {librosFormateados[i]}");
            }

            var masCaro = casoLinq.GetMayorPrecio(listaLibros);
            Console.WriteLine($"7. Libro más caro: {masCaro?.Titulo} ({masCaro?.Precio:C})");

            var masBarato = casoLinq.GetMenorPrecio(listaLibros);
            Console.WriteLine($"8. Libro más barato: {masBarato?.Titulo} ({masBarato?.Precio:C})");

            var sobrePromedio = casoLinq.GetMayorPromedio(listaLibros);
            Console.WriteLine($"9. Cantidad de libros con precio mayor al promedio: {sobrePromedio.Count}");

            var ordenadosDesc = casoLinq.GetOrdenadosPorTituloDesc(listaLibros);
            Console.WriteLine("10. Libros ordenados desc (primeros 3):");
            for (int i = 0; i < Math.Min(3, ordenadosDesc.Count); i++)
            {
                Console.WriteLine($"    {ordenadosDesc[i].Titulo}");
            }
        }
    }
}