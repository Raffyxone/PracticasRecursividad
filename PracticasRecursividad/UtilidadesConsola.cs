using System;

namespace PracticasRecursividad
{
    class UtilidadesConsola
    {
        public void MostrarTitulo(string titulo, ConsoleColor color)
        {
            Console.Clear();
            Console.ForegroundColor = color;
            Console.WriteLine(titulo);
            Console.WriteLine("");
            Console.ResetColor();
        }

        public void MostrarError(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("");
            Console.WriteLine(mensaje);
            Console.ResetColor();
        }

        public void MostrarResultado(string mensaje)
        {
            Console.WriteLine("");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("*** RESULTADO ***");
            Console.WriteLine("");
            Console.ResetColor();
            Console.WriteLine(mensaje);
        }

        public void MostrarOpcionMenu(string mensaje, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(mensaje);
            Console.ResetColor();
        }

        public void Pausar()
        {
            Console.WriteLine("");
            Console.Write("Presione Enter para continuar");
            Console.ReadLine();
        }

        public double LeerDouble(string mensaje, double minimo, double maximo)
        {
            double resultado = 0;
            bool esValido = false;

            while (!esValido)
            {
                Console.Write(mensaje);
                string entrada = Console.ReadLine()!;

                if (double.TryParse(entrada, out resultado))
                {
                    if (resultado >= minimo && resultado <= maximo)
                    {
                        esValido = true;
                    }
                    else
                    {
                        MostrarError($"Error: El valor debe estar entre {minimo} y {maximo}.");
                        Console.WriteLine("");
                    }
                }
                else
                {
                    MostrarError("Error: Debe ingresar un valor numérico válido.");
                    Console.WriteLine("");
                }
            }

            return resultado;
        }

        public int LeerEntero(string mensaje, int minimo)
        {
            int resultado = 0;
            bool esValido = false;

            while (!esValido)
            {
                Console.Write(mensaje);
                string entrada = Console.ReadLine()!;

                if (int.TryParse(entrada, out resultado))
                {
                    if (resultado >= minimo)
                    {
                        esValido = true;
                    }
                    else
                    {
                        MostrarError($"Error: El valor no puede ser menor a {minimo}.");
                        Console.WriteLine("");
                    }
                }
                else
                {
                    MostrarError("Error: Debe ingresar un número entero válido.");
                    Console.WriteLine("");
                }
            }

            return resultado;
        }
    }
}