using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazor.Pages
{
    public class BinomioModel : PageModel
    {
        [BindProperty]
        public int A { get; set; }

        [BindProperty]
        public int B { get; set; }

        [BindProperty]
        public int X { get; set; }

        [BindProperty]
        public int Y { get; set; }

        [BindProperty]
        public int N { get; set; }

        public double Resultado { get; set; }

        public bool Calculado { get; set; }

        public string Procedimiento { get; set; }

        public void OnPost()
        {
            Resultado = 0;

            Procedimiento = "";

            for (int k = 0; k <= N; k++)
            {
                double factorialN = Factorial(N);

                double factorialK = Factorial(k);

                double factorialNK = Factorial(N - k);

                double combinacion =
                    factorialN / (factorialK * factorialNK);

                double potencia1 =
                    Math.Pow(A * X, N - k);

                double potencia2 =
                    Math.Pow(B * Y, k);

                double termino =
                    combinacion *
                    potencia1 *
                    potencia2;

                Resultado += termino;

                Procedimiento +=
                    "k = " + k + "<br/>" +

                    "C(" + N + "," + k + ") = " +
                    N + "! / (" + k + "! * (" + N + "-" + k + ")!) = " +
                    combinacion + "<br/>" +

                    "(" + (A * X) + ")^" + (N - k) +
                    " = " + potencia1 + "<br/>" +

                    "(" + (B * Y) + ")^" + k +
                    " = " + potencia2 + "<br/>" +

                    "Término = " + combinacion +
                    " * " + potencia1 +
                    " * " + potencia2 +
                    " = " + termino + "<br/><br/>";
            }

            Procedimiento +=
                "<strong>Resultado Final = " + Resultado + "</strong>";

            Calculado = true;
        }

        public double Factorial(int numero)
        {
            double resultado = 1;

            for (int i = 1; i <= numero; i++)
            {
                resultado *= i;
            }

            return resultado;
        }
    }
}