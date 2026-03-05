using System;

namespace PracticasRecursividad
{
    class Program
    {
        static void Main()
        {
            ActivoFijo activo = new ActivoFijo();
            Inversion inversion = new Inversion();
            UtilidadesConsola consola = new UtilidadesConsola();
            bool continuar = true;

            while (continuar)
            {
                consola.MostrarTitulo("*** MENÚ PRINCIPAL: PRÁCTICAS DE RECURSIVIDAD ***", ConsoleColor.Cyan);

                consola.MostrarOpcionMenu("1. Cálculo de Depreciación", ConsoleColor.Yellow);
                consola.MostrarOpcionMenu("2. Módulo de Capitalización", ConsoleColor.Yellow);
                consola.MostrarOpcionMenu("3. Salir", ConsoleColor.Yellow);
                Console.WriteLine("");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine()!;

                if (opcion == "1")
                {
                    consola.MostrarTitulo("*** INGRESO DE DATOS: DEPRECIACIÓN ***", ConsoleColor.Green);

                    double v = consola.LeerDouble("Ingrese el valor de compra original: ", 0.01, double.MaxValue);
                    double d = consola.LeerDouble("Ingrese la tasa de depreciación anual en porcentaje (0 - 100): ", 0.0, 100.0);
                    int t = consola.LeerEntero("Ingrese los años de vida útil transcurridos: ", 0);

                    double valorFinal = activo.CalcularValorResidual(v, d, t);
                    consola.MostrarResultado($"El valor contable del activo al final del año {t} es: ${valorFinal.ToString("F2")}");

                    consola.Pausar();
                }
                else if (opcion == "2")
                {
                    consola.MostrarTitulo("*** INGRESO DE DATOS: CAPITALIZACIÓN ***", ConsoleColor.Green);

                    double m = consola.LeerDouble("Ingrese el capital inicial depositado: ", 0.01, double.MaxValue);
                    double x = consola.LeerDouble("Ingrese la tasa de interés anual en porcentaje: ", 0.0, double.MaxValue);
                    int n = consola.LeerEntero("Ingrese el tiempo de la inversión en años: ", 0);

                    double montoFinal = inversion.CalcularMontoAcumulado(m, x, n);
                    consola.MostrarResultado($"El monto total acumulado después de {n} años es: ${montoFinal.ToString("F2")}");

                    consola.Pausar();
                }
                else if (opcion == "3")
                {
                    continuar = false;
                }
                else
                {
                    consola.MostrarError("Error: Opción no válida.");
                    consola.Pausar();
                }
            }
        }
    }
}