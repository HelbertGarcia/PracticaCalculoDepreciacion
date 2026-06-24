using System;
using System.Globalization;

namespace PracticaCalculoDepreciacion
{
    public static class MenuManager
    {
        /// <summary>
        /// Coordina y ejecuta el flujo completo de la interfaz de usuario en consola.
        /// </summary>
        public static void Iniciar()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("   SISTEMA DE DEPRECIACIÓN RECURSIVA v1.0         ");
            Console.WriteLine("==================================================\n");

            // 1. Captura de datos validados
            decimal V = LeerDecimal("Ingrese el costo de compra original (V): ");
            decimal d = LeerDecimal("Ingrese la tasa de depreciación anual % (d): ");
            int t = LeerEntero("Ingrese los años de vida útil transcurridos (t): ");

            // 2. Llamada al componente de cálculo recursivo
            decimal valorContable = CalculoDepreciacion.CalcularValorResidual(V, d, t);

            // 3. Despliegue de resultados en pantalla
            MostrarResultados(V, d, t, valorContable);

            Console.WriteLine("Presione cualquier tecla para finalizar...");
            Console.ReadKey();
        }

        /// <summary>
        /// Muestra de forma estructurada los resultados finales con formato de dos decimales.
        /// </summary>
        private static void MostrarResultados(decimal costoInicial, decimal tasa, int anos, decimal total)
        {
            Console.WriteLine("\n==================================================");
            Console.WriteLine("               RESULTADOS DEL CÁLCULO             ");
            Console.WriteLine("==================================================");
            Console.WriteLine($" Costo Inicial (V):           {costoInicial:N2}");
            Console.WriteLine($" Tasa de Depreciación (d):    {tasa:N2}%");
            Console.WriteLine($" Años Transcurridos (t):      {anos} años");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($" Valor Contable Final (V(t)): {total:N2}");
            Console.WriteLine("==================================================\n");
        }

        /// <summary>
        /// Solicita y valida que la entrada de consola sea un número decimal positivo.
        /// </summary>
        private static decimal LeerDecimal(string mensaje)
        {
            decimal valor;
            while (true)
            {
                Console.Write(mensaje);
                string entrada = Console.ReadLine() ?? "";
                if (decimal.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out valor) && valor >= 0)
                {
                    return valor;
                }
                Console.WriteLine("[Error] Entrada inválida. Ingrese un número decimal positivo.");
            }
        }

        /// <summary>
        /// Solicita y valida que la entrada de consola sea un entero positivo (evita años negativos).
        /// </summary>
        private static int LeerEntero(string mensaje)
        {
            int valor;
            while (true)
            {
                Console.Write(mensaje);
                string entrada = Console.ReadLine() ?? "";
                if (int.TryParse(entrada, out valor) && valor >= 0)
                {
                    return valor;
                }
                Console.WriteLine("[Error] Entrada inválida. No se permiten años negativos ni letras.");
            }
        }
    }
}