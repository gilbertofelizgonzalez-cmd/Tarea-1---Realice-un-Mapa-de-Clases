using System;

namespace ProyectoComunidad
{
    public class Administrador : Docente
    {
        public string PuestoDirectivo { get; set; }

        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine($"   Cargo: {PuestoDirectivo}");
        }
    }
}