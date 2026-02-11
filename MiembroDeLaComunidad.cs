using System;

namespace ProyectoComunidad
{
    public class MiembroDeLaComunidad
    {
        public string Id { get; set; } = "S/N";
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;

        public virtual void MostrarDatos()
        {
            Console.WriteLine($"\nNombre Completo: {Nombre} {Apellido} (ID: {Id})");
        }
    }
}