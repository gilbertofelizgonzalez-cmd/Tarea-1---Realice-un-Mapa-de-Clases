using System;

namespace ProyectoComunidad
{
    public class ExAlumno : MiembroDeLaComunidad
    {
        public int Egreso { get; set; }

        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine($"   Año de Egreso: {Egreso}");
        }
    }
}