using System;

namespace ProyectoComunidad
{
    public class Estudiante : MiembroDeLaComunidad
    {
        public string Matricula { get; set; }
        public string Carrera { get; set; }
        public int AnioIngreso { get; set; }
        public double IndiceAcademico { get; set; }

        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine($"   Matrícula: {Matricula} | Carrera: {Carrera} | Ingreso: {AnioIngreso}");
        }
    }
}