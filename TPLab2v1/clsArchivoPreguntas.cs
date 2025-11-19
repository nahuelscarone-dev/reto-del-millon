using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO; //Agregamos esto para el uso de archivos

namespace TPLab2v1
{
    /*
        Clase que se usa para crear todos los métodos relacionados al procesamiento del archivo
    */
    public class clsArchivoPreguntas
    {
        public string rutaArchivo { get; set; }

        public clsArchivoPreguntas(string rutaArchivo) 
        {
            this.rutaArchivo = rutaArchivo;  
        }

        public List<string> leerArchivoCompleto() 
        { 
            /* Método que lee todas las líneas del archivo y las guarda en una lista, para luego retornarla */

            List<string> lineasArchivo = File.ReadAllLines(rutaArchivo).ToList();
            return lineasArchivo;
        }

    }
}

