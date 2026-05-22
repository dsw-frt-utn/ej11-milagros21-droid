using System;
using System.Collections.Generic;
using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Collections
{
    public class CasoDictionary
    {
        
        private Dictionary<int, Alumno> _diccionarioAlumnos = new Dictionary<int, Alumno>();
        public void AgregarAlumno(Alumno alumno)
        {
            if (alumno != null && !_diccionarioAlumnos.ContainsKey(alumno.Id))
            {
                _diccionarioAlumnos.Add(alumno.Id, alumno);
            }
        }
        public Alumno BuscarPorId(int id)
        {
            if (_diccionarioAlumnos.TryGetValue(id, out var alumno))
            {
                return alumno;
            }
            return null;
        }
        public Dictionary<int, Alumno> ObtenerDiccionario()
        {
            return _diccionarioAlumnos;
        }
        public void EliminarPorId(int id)
        {
            _diccionarioAlumnos.Remove(id);
        }
    }
}