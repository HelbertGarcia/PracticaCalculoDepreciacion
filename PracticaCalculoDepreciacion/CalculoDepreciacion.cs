using System;

namespace PracticaCalculoDepreciacion
{
    public static class CalculoDepreciacion
    {
        public static decimal CalcularValorResidual(decimal costoInicial, decimal tasaDepreciacion, int anosTranscurridos)
        {
            decimal r = 1 - (tasaDepreciacion / 100);
            return EjecutarDepreciacionRecursiva(costoInicial, r, anosTranscurridos);
        }

        private static decimal EjecutarDepreciacionRecursiva(decimal v, decimal r, int t)
        {
            if (t <= 0)
            {
                return v;
            }

            return EjecutarDepreciacionRecursiva(v, r, t - 1) * r;
        }
    }
}