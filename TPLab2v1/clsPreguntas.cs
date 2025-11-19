using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TPLab2v1
{
    /*
        Clase que se usa para almacenar todas las preguntas (los objetos de la clase clsPregunta)
    */
    public class clsPreguntas
    {
        public List<clsPregunta> listaPreguntas;

        private clsArchivoPreguntas objetoArchivo;

        public clsPreguntas()
        {
            /*
                Constructor. 
                -Le asignamos valores a listaPreguntas y archivo (le pasamos valor al atributo rutaArchivo).
                -Creamos una lista que contiene todas las líneas del archivo.
                -Recorremos la lista y añadimos cada pregunta a la listaPreguntas, que alamacena todas las preguntas.
            */

            listaPreguntas = new List<clsPregunta>();

            objetoArchivo = new clsArchivoPreguntas("./preguntas.txt"); //El atributo rutaArchivo toma este valor

            List<string> preguntas = objetoArchivo.leerArchivoCompleto(); //Preguntas almacena todas las preguntas

            int numeroElemento = 0;
            int cantidadError = 0;
            preguntas.ForEach(elem =>
            {
                string[] vectorPregunta = elem.Split(';');

                if(vectorPregunta.Length == 8)
                {
                    string[] vectorRespuestasPorPregunta = new string[] { vectorPregunta[3], vectorPregunta[4], vectorPregunta[5], vectorPregunta[6] };

                    //Creamos el objeto pregunta
                    clsPregunta pregunta = new clsPregunta(Convert.ToInt32(vectorPregunta[0]), Convert.ToInt32(vectorPregunta[1]), vectorPregunta[2], vectorRespuestasPorPregunta.ToList(), vectorPregunta[7]);

                    //Añadimos el objeto a la listaPreguntas
                    listaPreguntas.Add(pregunta);

                    numeroElemento++;
                }
                else
                {
                    cantidadError++;
                    MessageBox.Show($"Error de formato en el elemento: {numeroElemento}. Error número {cantidadError}");
                }

                //Hacemos todo esto por cada elemento de la lista "preguntas", es decir, por cada línea del archivo.
            });
        }

        public List<clsPregunta> obtenerPreguntasPorNivel(int nivelActual)
        {
            /* Método que obtiene todas las preguntas de un determinado nivel */

            var respuesta = listaPreguntas.FindAll(elem => elem.nivel.Equals(nivelActual));
            return respuesta;
        }

        public clsPregunta obtenerPreguntaAleatoria(List<clsPregunta> lista)
        {
            /* Método que elige un elemento de una lista de forma aleatoria */

            Random random = new Random();

            // Elegir un índice aleatorio
            int indiceAleatorio = random.Next(lista.Count); // Genera un número entre 0 y Count - 1

            // Obtener el elemento aleatorio
            clsPregunta preguntaSeleccionada = lista[indiceAleatorio];

            return preguntaSeleccionada;
        }

        public string[] desordenarVectorAleatoriamente(string[] vector) 
        {
            /* Método que desordena un vector cualquiera. La usamos para desordenar el vectorRespuestasPorPregunta */

            Random random = new Random();

            var vectorDesordenado = vector.OrderBy(elem => random.Next()).ToArray();

            return vectorDesordenado;
        }
    }
}