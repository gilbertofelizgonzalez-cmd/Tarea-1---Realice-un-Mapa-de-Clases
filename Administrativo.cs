using System;

namespace ProyectoComunidad
{
    public class Administrativo : Empleado
    {
        public string Departamento { get; set; }

        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine($"   Departamento: {Departamento}");
        }
    }
}