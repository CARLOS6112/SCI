using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SCI
{
    // Subsistema centralizado de control, ruteo y telemetria
    internal class PanelCentral
    {
        private List<SensorDireccionable> redDeSensores;
        private Random simuladorSensores;

        // Propiedades de validacion de suministro electrico redundante
        private bool energiaPrincipal;
        private bool energiaRespaldo;

        public PanelCentral()
        {
            redDeSensores = new List<SensorDireccionable>();
            simuladorSensores = new Random();
            energiaPrincipal = true;
            energiaRespaldo = true;
        }

        // Incorpora un nuevo nodo de deteccion a la memoria del panel
        public void ConectarSensor(SensorDireccionable sensor)
        {
            redDeSensores.Add(sensor);
        }

        // Bucle principal de monitoreo y evaluacion de la infraestructura
        public void EjecutarMonitoreoContinuo()
        {
            // Validacion de redundancia electrica requerida por el cliente
            if (!energiaPrincipal && !energiaRespaldo)
            {
                Console.WriteLine("[Fallo de Sistema] No hay suministro electrico en el panel.");
                return;
            }

            bool evacuacionRequerida = false;

            while (!evacuacionRequerida)
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA CONTRA INCENDIOS - TELEMETRIA EN VIVO ===");
                Console.WriteLine($"Suministro electrico: Principal [{energiaPrincipal}] | Respaldo [{energiaRespaldo}]");
                Console.WriteLine("Monitoreando turbogeneradores y zonas adyacentes . . .\n");

                foreach (var sensor in redDeSensores)
                {
                    // Simulacion de fluctuacion en la planta por ciclo de reloj
                    sensor.RegistrarLectura(simuladorSensores.Next(0, 5));

                    // Renderizado del estado del nodo segun los umbrales operativos
                    if (sensor.LecturaAnalogica >= 50)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"[PELIGRO] Nodo {sensor.Identificador} ({sensor.TipoSensor}) | Nivel: {sensor.LecturaAnalogica}");
                        Console.ResetColor();
                    }
                    else if (sensor.LecturaAnalogica >= 35)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"[ALERTA] Nodo {sensor.Identificador} ({sensor.TipoSensor}) | Nivel: {sensor.LecturaAnalogica}");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"[NORMAL] Nodo {sensor.Identificador} ({sensor.TipoSensor}) | Nivel: {sensor.LecturaAnalogica}");
                    }

                    // Evaluacion de la condicion de disparo general
                    if (sensor.EstadoCritico)
                    {
                        evacuacionRequerida = true;
                    }
                }

                if (evacuacionRequerida)
                {
                    ActivarProtocoloEvacuacion();
                }
                else
                {
                    // Intervalo de barrido (Polling rate)
                    Thread.Sleep(1000);
                }
            }
        }

        // Rutina de ejecucion de salidas de emergencia
        private void ActivarProtocoloEvacuacion()
        {
            Console.WriteLine("\n==================================================");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(" --> INCENDIO CONFIRMADO. EVACUACION INMINENTE <-- ");
            Console.WriteLine(" --> ACTIVANDO LUCES ESTROBOSCOPICAS <-- ");
            Console.ResetColor();
            Console.WriteLine("==================================================");

            // Emision de frecuencia de alerta de alto impacto
            for (int i = 0; i < 15; i++)
            {
                Console.Beep(2500, 150);
                Console.Beep(1200, 150);
            }
        }
    }
}