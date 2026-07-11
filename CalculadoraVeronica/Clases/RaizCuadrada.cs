using System;

namespace CalculadoraVeronica.Clases
{
    public class RaizCuadrada
    {
        public double Calcular(double numero)
        {
            if (numero < 0)
                throw new Exception(
                    "No existe raíz cuadrada de números negativos.");

            return Math.Sqrt(numero);
        }
    }
}