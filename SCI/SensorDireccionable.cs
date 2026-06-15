using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCI
{
    // Entidad que representa la unidad fisica de deteccion en el lazo
    internal class SensorDireccionable
    {
        public string Identificador { get; set; }
        public string TipoSensor { get; private set; }
        public int LecturaAnalogica { get; private set; }
        public bool EstadoCritico { get; private set; }

        public SensorDireccionable(string identificador, string tipoSensor)
        {
            Identificador = identificador;
            TipoSensor = tipoSensor;
            LecturaAnalogica = 22; // Nivel base de lectura termica o densidad de particulas
            EstadoCritico = false;
        }

        // Metodo de actualizacion de datos de telemetria del sensor
        public void RegistrarLectura(int incremento)
        {
            LecturaAnalogica += incremento;

            // Umbral de disparo critico establecido para evacuacion
            if (LecturaAnalogica >= 60)
            {
                EstadoCritico = true;
            }
        }
    }
}