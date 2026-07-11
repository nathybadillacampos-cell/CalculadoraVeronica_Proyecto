using System;

namespace CalculadoraVeronica.Clases
{
    public class Division
    {
        public double Calcular(double a, double b)
        {
            if (b == 0)
                throw new Exception(
                    "No se puede dividir entre cero.");

            return a / b;
        }
    }
}