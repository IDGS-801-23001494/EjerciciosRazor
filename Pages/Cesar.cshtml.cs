using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazor.Pages
{
    public class CesarModel : PageModel
    {
        [BindProperty]
        public string Mensaje { get; set; }

        [BindProperty]
        public int N { get; set; }

        [BindProperty]
        public string Accion { get; set; }

        public string Resultado { get; set; }

        public void OnPost()
        {
            string alfabeto = "ABCDEFGHIJKLMNÑOPQRSTUVWXYZ";
            Resultado = "";

            Mensaje = Mensaje.ToUpper();

            foreach (char letra in Mensaje)
            {
                int posicion = alfabeto.IndexOf(letra);

                if (posicion == -1)
                {
                    Resultado += letra;
                }
                else
                {
                    int nuevaPosicion;

                    if (Accion == "codificar")
                    {
                        nuevaPosicion = (posicion + N) % alfabeto.Length;
                    }
                    else
                    {
                        nuevaPosicion = (posicion - N) % alfabeto.Length;

                        if (nuevaPosicion < 0)
                        {
                            nuevaPosicion += alfabeto.Length;
                        }
                    }

                    Resultado += alfabeto[nuevaPosicion];
                }
            }
        }
    }
}