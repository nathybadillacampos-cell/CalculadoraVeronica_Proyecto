/*
 * Nombre: Verónica Badilla Campos
 * Proyecto: Calculadora Web
 * Curso: Programación
 *
 * Descripción:
 * Este programa consiste en una calculadora web desarrollada
 * utilizando ASP.NET y Programación Orientada a Objetos.
 * Cada operación matemática se encuentra en una clase diferente.
 * Además, se utilizan validaciones y estructuras try-catch
 * para controlar posibles errores durante la ejecución.
 */

using System;
using CalculadoraVeronica.Clases;

namespace CalculadoraVeronica
{
    public partial class Calculadora : System.Web.UI.Page
    {
        // Guarda el primer número ingresado
        private static double numero1;

        // Guarda la operación seleccionada
        private static string operacion;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        // Agrega el número presionado a la pantalla
        protected void Numero_Click(object sender, EventArgs e)
        {
            System.Web.UI.WebControls.Button btn =
                (System.Web.UI.WebControls.Button)sender;

            txtPantalla.Text += btn.Text;
        }

        // Guarda el número y la operación suma
        protected void btnSumar_Click(object sender, EventArgs e)
        {
            try
            {
                numero1 = Convert.ToDouble(txtPantalla.Text);
                operacion = "+";
                txtPantalla.Text = "";
                lblResultado.Text = "";
            }
            catch
            {
                lblResultado.Text = "Debe ingresar un número válido.";
            }
        }

        // Guarda el número y la operación resta
        protected void btnRestar_Click(object sender, EventArgs e)
        {
            try
            {
                numero1 = Convert.ToDouble(txtPantalla.Text);
                operacion = "-";
                txtPantalla.Text = "";
                lblResultado.Text = "";
            }
            catch
            {
                lblResultado.Text = "Debe ingresar un número válido.";
            }
        }

        // Guarda el número y la operación multiplicación
        protected void btnMultiplicar_Click(object sender, EventArgs e)
        {
            try
            {
                numero1 = Convert.ToDouble(txtPantalla.Text);
                operacion = "*";
                txtPantalla.Text = "";
                lblResultado.Text = "";
            }
            catch
            {
                lblResultado.Text = "Debe ingresar un número válido.";
            }
        }

        // Guarda el número y la operación división
        protected void btnDividir_Click(object sender, EventArgs e)
        {
            try
            {
                numero1 = Convert.ToDouble(txtPantalla.Text);
                operacion = "/";
                txtPantalla.Text = "";
                lblResultado.Text = "";
            }
            catch
            {
                lblResultado.Text = "Debe ingresar un número válido.";
            }
        }

        // Ejecuta la operación seleccionada
        protected void btnIgual_Click(object sender, EventArgs e)
        {
            try
            {
                double numero2 =
                    Convert.ToDouble(txtPantalla.Text);

                double resultado = 0;

                switch (operacion)
                {
                    case "+":
                        resultado =
                            new Suma().Calcular(numero1, numero2);
                        break;

                    case "-":
                        resultado =
                            new Resta().Calcular(numero1, numero2);
                        break;

                    case "*":
                        resultado =
                            new Multiplicacion().Calcular(numero1, numero2);
                        break;

                    case "/":
                        resultado =
                            new Division().Calcular(numero1, numero2);
                        break;
                }

                // El resultado se muestra solamente en la pantalla
                txtPantalla.Text = resultado.ToString();

                // Se limpia la etiqueta inferior
                lblResultado.Text = "";
            }
            catch (Exception ex)
            {
                lblResultado.Text = ex.Message;
            }
        }

        // Calcula potencia al cuadrado
        protected void btnPotencia2_Click(object sender, EventArgs e)
        {
            try
            {
                double numero =
                    Convert.ToDouble(txtPantalla.Text);

                double resultado =
                    new Potencia2().Calcular(numero);

                txtPantalla.Text = resultado.ToString();
                lblResultado.Text = "";
            }
            catch (Exception ex)
            {
                lblResultado.Text = ex.Message;
            }
        }

        // Calcula potencia al cubo
        protected void btnPotencia3_Click(object sender, EventArgs e)
        {
            try
            {
                double numero =
                    Convert.ToDouble(txtPantalla.Text);

                double resultado =
                    new Potencia3().Calcular(numero);

                txtPantalla.Text = resultado.ToString();
                lblResultado.Text = "";
            }
            catch (Exception ex)
            {
                lblResultado.Text = ex.Message;
            }
        }

        // Calcula raíz cuadrada
        protected void btnRaiz_Click(object sender, EventArgs e)
        {
            try
            {
                double numero =
                    Convert.ToDouble(txtPantalla.Text);

                double resultado =
                    new RaizCuadrada().Calcular(numero);

                txtPantalla.Text = resultado.ToString();
                lblResultado.Text = "";
            }
            catch (Exception ex)
            {
                lblResultado.Text = ex.Message;
            }
        }

        // Calcula factorial
        protected void btnFactorial_Click(object sender, EventArgs e)
        {
            try
            {
                int numero =
                    Convert.ToInt32(txtPantalla.Text);

                long resultado =
                    new Factorial().Calcular(numero);

                txtPantalla.Text = resultado.ToString();
                lblResultado.Text = "";
            }
            catch (Exception ex)
            {
                lblResultado.Text = ex.Message;
            }
        }

        // Genera la serie Fibonacci
        protected void btnFibonacci_Click(object sender, EventArgs e)
        {
            try
            {
                int cantidad =
                    Convert.ToInt32(txtPantalla.Text);

                Fibonacci fibonacci =
                    new Fibonacci();

                // Fibonacci se muestra abajo porque es una serie
                lblResultado.Text =
                    fibonacci.Generar(cantidad);
            }
            catch (Exception ex)
            {
                lblResultado.Text = ex.Message;
            }
        }

        // Limpia la calculadora
        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = "";
            lblResultado.Text = "";
            numero1 = 0;
            operacion = "";

            txtPantalla.Focus();
        }
    }
}