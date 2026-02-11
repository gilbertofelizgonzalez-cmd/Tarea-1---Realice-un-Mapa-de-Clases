using System;

namespace ProyectoComunidad
{
    public class Empleado : MiembroDeLaComunidad
    {
        // Se eliminó la propiedad SueldoBruto

        public override void MostrarDatos()
        {
            base.MostrarDatos(); // Solo muestra Nombre y Apellido
        }
    }
}