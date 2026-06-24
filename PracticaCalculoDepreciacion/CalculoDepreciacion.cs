namespace PracticaCalculoDepreciacion
{
    public static class CalculoDepreciacion
    {
        /// <summary>
        /// Realiza la preparación de los factores financieros y dispara el cálculo residual
        /// </summary>
        /// <param name="costoInicial"></param>
        /// <param name="tasaDepreciacion"></param>
        /// <param name="anosTranscurridos"></param>
        /// <returns></returns>
        public static decimal CalcularValorResidual(decimal costoInicial, decimal tasaDepreciacion, int anosTranscurridos)
        {
            decimal r = 1 - (tasaDepreciacion / 100);
            return EjecutarDepreciacionRecursiva(costoInicial, r, anosTranscurridos);
        }

        /// <summary>
        /// Calcula de manera recursiva el valor contable final después de t años aplicando la tasa de depreciación r.
        /// </summary>
        /// <param name="v"></param>
        /// <param name="r"></param>
        /// <param name="t"></param>
        /// <returns></returns>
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