using System;
using System.Collections.Generic;
using System.Linq;
using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Collections
{
    public class CasoLinq
    {
     
        public Libro GetPrimero(List<Libro> libros)
        {
            return libros.FirstOrDefault();
        }
        public Libro GetUltimo(List<Libro> libros)
        {
            return libros.LastOrDefault();
        }
        public decimal GetTotalPrecios(List<Libro> libros)
        {
            return libros.Sum(l => l.Precio);
        }
        public double GetPromedioPrecios(List<Libro> libros)
        {
            if (!libros.Any()) return 0;
            return (double)libros.Average(l => l.Precio);
        }
        public List<Libro> GetListById(List<Libro> libros)
        {
            return libros.Where(l => l.Id > 15).ToList();
        }
        public List<string> GetLibros(List<Libro> libros)
        {
            return libros.Select(l => $"{l.Titulo} - {l.Precio:C}").ToList();
        }
        public Libro GetMayorPrecio(List<Libro> libros)
        {
            return libros.OrderByDescending(l => l.Precio).FirstOrDefault();
        }
        public Libro GetMenorPrecio(List<Libro> libros)
        {
            return libros.OrderBy(l => l.Precio).FirstOrDefault();
        }
        public List<Libro> GetMayorPromedio(List<Libro> libros)
        {
            if (!libros.Any()) return new List<Libro>();
            decimal promedio = libros.Average(l => l.Precio);
            return libros.Where(l => l.Precio > promedio).ToList();
        }
        public List<Libro> GetOrdenadosPorTituloDesc(List<Libro> libros)
        {
            return libros.OrderByDescending(l => l.Titulo).ToList();
        }
    }
}
