using System;
using System.Collections.Generic;
using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Collections
{
    public class CasoList
    {
        
        private List<Alumno> _alumnos = new List<Alumno>();
        public void AgregarAlumno(Alumno alumno)
        {
            _alumnos.Add(alumno);
        }
        public List<Alumno> ObtenerAlumnos()
        {
            return _alumnos;
        }
        public Alumno BuscarPorNombre(string nombre)
        {
            foreach (var alumno in _alumnos)
            {
                if (alumno.Nombre == nombre)
                {
                    return alumno;
                }
            }
            return null;
        }
        public void EliminarAlumno(Alumno alumno)
        {
            _alumnos.Remove(alumno);
        }
        public void EliminarEnPosicion(int posicion)
        {
            if (posicion >= 0 && posicion < _alumnos.Count)
            {
                _alumnos.RemoveAt(posicion);
            }
        }
    }
}