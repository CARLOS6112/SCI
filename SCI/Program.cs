using SCI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCI
{
    // Clase principal de punto de entrada de la aplicacion
    internal class Program
    {
        static void Main(string[] args)
        {
            // Inicializacion del controlador del sistema
            PanelCentral panelFenix = new PanelCentral();

            // Mapeo inicial de la red de sensores cumpliendo con la documentacion
            panelFenix.ConectarSensor(new SensorDireccionable("TURBINA-A", "Temperatura"));
            panelFenix.ConectarSensor(new SensorDireccionable("TURBINA-B", "Temperatura"));
            panelFenix.ConectarSensor(new SensorDireccionable("CUARTO-CONTROL", "Humo"));
            panelFenix.ConectarSensor(new SensorDireccionable("PASILLO-SALIDA", "Estacion Manual"));

            // Arranque del motor de monitoreo
            panelFenix.EjecutarMonitoreoContinuo();

            Console.WriteLine("\nPresione cualquier tecla para finalizar la ejecucion . . .");
            Console.ReadKey();
        }
    }
}