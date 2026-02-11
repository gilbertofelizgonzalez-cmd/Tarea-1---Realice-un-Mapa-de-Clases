using System;

namespace ProyectoComunidad
{
    public class Maestro : Docente
    {
        public string MateriaPrincipal { get; set; }
        public string AulaAsignada { get; set; }

        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine($"   Materia: {MateriaPrincipal} | Aula: {AulaAsignada}");
        }
    }
}