using PracticaCalculoDepreciacion;
using System.Globalization;

internal class Program
{
    private static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        Console.WriteLine("==================================================");
        Console.WriteLine("   SISTEMA DE DEPRECIACIÓN RECURSIVA v1.0         ");
        Console.WriteLine("==================================================\n");

        decimal V = LeerDecimal("Ingrese el costo de compra original (V): ");
        decimal d = LeerDecimal("Ingrese la tasa de depreciación anual % (d): ");
        int t = LeerEntero("Ingrese los años de vida útil transcurridos (t): ");

        decimal valorContable = CalculoDepreciacion.CalcularValorResidual(V, d, t);

        Console.WriteLine("\n==================================================");
        Console.WriteLine("               RESULTADOS DEL CÁLCULO             ");
        Console.WriteLine("==================================================");
        Console.WriteLine($" Costo Inicial (V):           {V:N2}");
        Console.WriteLine($" Tasa de Depreciación (d):    {d:N2}%");
        Console.WriteLine($" Años Transcurridos (t):      {t} años");
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine($" Valor Contable Final (V(t)): {valorContable:N2}");
        Console.WriteLine("==================================================\n");

        Console.WriteLine("Presione cualquier tecla para finalizar...");
        Console.ReadKey();
    }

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
