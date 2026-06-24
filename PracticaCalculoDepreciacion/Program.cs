using System;
using System.Globalization;

namespace PracticaCalculoDepreciacion
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            // Configuración del separador decimal universal (.)
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            // Delegar el control total a la clase encargada del menú e interfaz
            MenuManager.Iniciar();
        }
    }
}