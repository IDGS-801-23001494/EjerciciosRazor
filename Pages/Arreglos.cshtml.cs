using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazor.Pages
{
    public class ArreglosModel : PageModel
    {
        public List<int> Numeros { get; set; }

        public List<int> NumerosOrdenados { get; set; }

        public int Suma { get; set; }

        public double Promedio { get; set; }

        public string Moda { get; set; }

        public double Mediana { get; set; }
        public string Procedimiento { get; set; }

        public void OnGet()
        {
            Random random = new Random();

            Numeros = new List<int>();

            for (int i = 0; i < 20; i++)
            {
                Numeros.Add(random.Next(0, 101));
            }

            Suma = Numeros.Sum();

            Promedio = Numeros.Average();

            NumerosOrdenados = Numeros.OrderBy(x => x).ToList();

            var grupos = Numeros
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count());

            int maxRepeticiones = grupos.First().Count();

            if (maxRepeticiones == 1)
            {
                Moda = "No hay moda";
            }
            else
            {
                var modas = grupos
                    .Where(g => g.Count() == maxRepeticiones)
                    .Select(g => g.Key);

                Moda = string.Join(", ", modas);
            }

            int mitad = NumerosOrdenados.Count / 2;

            Mediana = (NumerosOrdenados[mitad - 1] + NumerosOrdenados[mitad]) / 2.0;
        }
    }
}