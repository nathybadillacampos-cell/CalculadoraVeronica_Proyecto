using System;

namespace CalculadoraVeronica.Clases
{
    public class Factorial
    {
        public long Calcular(int numero)
        {
            if (numero < 0)
                throw new Exception(
                    "No se puede calcular factorial de números negativos.");

            long resultado = 1;

            for (int i = 1; i <= numero; i++)
            {
                resultado *= i;
            }

            return resultado;
        }
    }
}