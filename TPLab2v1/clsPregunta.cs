using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPLab2v1
{
    /*
        Clase que se va a utilizar para crear preguntas (objetos). 
    */
    public class clsPregunta
    {
        public int id { get; set; }
        public int nivel { get; set; }
        public string pregunta { get; set; }
        public List<string> opciones { get; set; }
        public string respuestaCorrecta { get; set; }

        public clsPregunta(int id, int nivel, string pregunta, List<string> opciones, string respuestaCorrecta)
        {
            this.id = id;
            this.nivel = nivel;
            this.pregunta = pregunta;
            this.respuestaCorrecta = respuestaCorrecta;
            this.opciones = opciones;
        }
    }
}
