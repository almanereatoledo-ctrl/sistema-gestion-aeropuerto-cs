using System;
using System.Collections;

namespace Aeropuerto
{
    class Program
    {
        public static void Main(string[] args)
        {
            // 1. Escenario: Aeropuerto "Nicolás Pagani" y carga de vuelos
            Aeropuerto A = new Aeropuerto("Nicolas Pagani", "Zona Sur");
            Console.WriteLine("AEROPUERTO NICOLAS PAGANI");
            Console.Write("¿Quiere agregar vuelos al aeropuerto? (s/n): ");
            string opcion = Console.ReadLine().ToLower();

            while (opcion == "s")
            {
                Console.Write("Ingrese el codigo de Vuelo: ");
                int codigo = int.Parse(Console.ReadLine());

                Console.Write("Ingrese la cantidad de cupos que tendra el vuelo: ");
                int cupos = int.Parse(Console.ReadLine());

                Console.Write("Ingrese la cantidad de Escalas: ");
                int cantDeEsc = int.Parse(Console.ReadLine());

                Console.Write("Ingrese origen del vuelo: ");
                string origen = Console.ReadLine();

                Console.Write("Ingrese destino del vuelo: ");
                string destino = Console.ReadLine();

                Console.Write("Ingrese la duracion del vuelo (en horas): ");
                double vueloDur = double.Parse(Console.ReadLine());

                Vuelo v = new Vuelo(codigo, cupos, cantDeEsc, origen, destino, vueloDur);
                A.AgregarVuelo(v);

                Console.Write("¿Quiere agregar otro vuelo? (s/n): ");
                opcion = Console.ReadLine().ToLower();
            }

            // 2. Simulación de venta de pasajes
            Console.Write("¿Quiere comprar un pasaje? (s/n): ");
            string op = Console.ReadLine().ToLower();

            while (op == "s")
            {
                Console.Write("Ingrese el codigo de vuelo al que quiere acceder: ");
                int cod = int.Parse(Console.ReadLine());

                Vuelo v = A.BuscarVueloPorCodigo(cod);

                if (v == null)
                {
                    Console.WriteLine("El vuelo no existe.");
                }
                else if (v.CupoLibre <= 0)
                {
                    Console.WriteLine("No hay cupos disponibles para este vuelo.");
                }
                else
                {
                    Console.Write("Ingrese su DNI: ");
                    string dni = Console.ReadLine();

                    Console.Write("Ingrese su nombre: ");
                    string nombre = Console.ReadLine();

                    Console.Write("Ingrese su apellido: ");
                    string apellido = Console.ReadLine();

                    Console.Write("Ingrese el nro de asiento: ");
                    int nroAsiento = int.Parse(Console.ReadLine());

                    Console.Write("Ingrese precio a abonar: ");
                    double precioAbonado = double.Parse(Console.ReadLine());

                    Pasajero p = new Pasajero(dni, nombre, apellido, nroAsiento, precioAbonado);
                    v.AgregarPasajero(p);
                    v.CupoLibre--;
                    Console.WriteLine("Pasaje vendido con éxito.");
                }

                Console.Write("¿Quiere comprar otro pasaje? (s/n): ");
                op = Console.ReadLine().ToLower();
            }

            // 3. Estadísticas al finalizar la venta
            int totalPasajes = 0;
            int pasajesNY = 0;
            int vuelosConEscala = 0;

            foreach (Vuelo v in A.Vuelos)
            {
                int cantPasajerosVuelo = v.Pasajeros.Count;
                totalPasajes += cantPasajerosVuelo;

                if (v.Destino == "New York" || v.Destino == "Nueva York")
                {
                    pasajesNY += cantPasajerosVuelo;
                }

                if (v.CantEscalas > 0)
                {
                    vuelosConEscala++;
                }
            }

            double porcentajeNY = 0;
            if (totalPasajes > 0)
            {
                porcentajeNY = ((double)pasajesNY / totalPasajes) * 100;
            }

            Console.WriteLine("Porcentaje de pasajes vendidos con destino a Nueva York: "+ porcentajeNY);
            Console.WriteLine("Total de vuelos con escala: "+ vuelosConEscala);

            // 4. Invocaciones finales: recursividad y ordenamiento
            Console.WriteLine("--- Vuelos con duracion menor a 10 horas ---");
            MenorA10H(A.Vuelos, 0);

            A.VuelosMasLLenos();

            Console.Write("Press any key to continue . . . ");
            Console.ReadKey(true);
        }

        public static void MenorA10H(ArrayList vuelos, int index)
        {
            if (index >= vuelos.Count)
            {
                return;
            }

            Vuelo v = (Vuelo)vuelos[index];
            if (v.DuracionVuelo < 10)
            {
                Console.WriteLine(v);
            }

            MenorA10H(vuelos, index + 1);
        }
    }
}