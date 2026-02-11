using System;

namespace ProyectoComunidad
{
    public class Docente : Empleado
    {
        public string Facultad { get; set; }
        public string Materias { get; set; }

        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine($"   Facultad: {Facultad}");
        }
    }
}