using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazor.Pages
{
    public class IMCModel : PageModel
    {
        [BindProperty]
        public double Peso { get; set; }

        [BindProperty]
        public double Altura { get; set; }

        public double IMC { get; set; }

        public string Clasificacion { get; set; }

        public string Imagen { get; set; }

        public void OnPost()
        {
            IMC = Peso / (Altura * Altura);

            if (IMC < 18)
            {
                Clasificacion = "Peso Bajo";
                Imagen = "/images/bajo.png";
            }
            else if (IMC < 25)
            {
                Clasificacion = "Peso Normal";
                Imagen = "/images/normal.png";
            }
            else if (IMC < 27)
            {
                Clasificacion = "Sobrepeso";
                Imagen = "/images/alto.png";
            }
            else if (IMC < 30)
            {
                Clasificacion = "Obesidad Grado I";
                Imagen = "/images/alto.png";
            }
            else if (IMC < 40)
            {
                Clasificacion = "Obesidad Grado II";
                Imagen = "/images/alto.png";
            }
            else
            {
                Clasificacion = "Obesidad Grado III";
                Imagen = "/images/alto.png";
            }
        }
    }
}