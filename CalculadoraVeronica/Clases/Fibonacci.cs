using System.Text;

namespace CalculadoraVeronica.Clases
{
    public class Fibonacci
    {
        public string Generar(int cantidad)
        {
            if (cantidad <= 0)
                return "Ingrese un número mayor que cero";

            int a = 0;
            int b = 1;

            StringBuilder serie =
                new StringBuilder();

            for (int i = 0; i < cantidad; i++)
            {
                serie.Append(a + " ");

                int temp = a + b;
                a = b;
                b = temp;
            }

            return serie.ToString();
        }
    }
}