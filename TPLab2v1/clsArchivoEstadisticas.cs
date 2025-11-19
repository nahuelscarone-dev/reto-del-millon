using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO; // Agregamos esto

namespace TPLab2v1
{
    public class clsArchivoEstadisticas
    {
        public string rutaArchivo { get; set; }

        public clsArchivoEstadisticas(string rutaArchivo) 
        { 
            this.rutaArchivo = rutaArchivo;

        }

        public List<string> leerArchivoCompleto()
        {
            /* Método que lee todas las líneas del archivo y las guarda en una lista, para luego retornarla */

            List<string> lineasArchivo = File.ReadAllLines(rutaArchivo).ToList();
            return lineasArchivo;
        }

        public string[] leerColumnasArchivo()
        {
            /* Método que lee todas las columnas de una línea del archivo y las guarda en una lista, para luego retornarla */

            //Leer el archivo
            List<string> lineasArchivo = leerArchivoCompleto();

            //Añadir datos a una lista de string
            string[] columnasLinea = lineasArchivo[0].Split(';');

            return columnasLinea;
        }

        public void modificarArchivo(int dineroSalvadoAcumulado, int dineroNoSalvadoAcumulado, int partidasGanadas, int partidasPerdidas, int millonesGanados)
        {
            //Leer el archivo
            List<string> lineasArchivo = leerArchivoCompleto();

            //Añadir datos a una lista de string
            string[] columnasLinea = lineasArchivo[0].Split(';');
            columnasLinea[0] = dineroSalvadoAcumulado.ToString();
            columnasLinea[1] = dineroNoSalvadoAcumulado.ToString();
            columnasLinea[2] = partidasGanadas.ToString();
            columnasLinea[3] = partidasPerdidas.ToString();
            columnasLinea[4] = millonesGanados.ToString();

            // Toma los elementos del arreglo columnas (["0", "0", "0"]) y los une en una sola cadena, separándolos con el punto y coma ("0;0;0").
            lineasArchivo[0] = string.Join(";", columnasLinea);

            // Sobreescribir el archivo, modificar los datos
            File.WriteAllLines(rutaArchivo, lineasArchivo);
        }

        public void borrarTodosLosDatos()
        {
            //Leer el archivo
            List<string> lineasArchivo = leerArchivoCompleto();

            //Añadir datos a una lista de string
            string[] columnasLinea = lineasArchivo[0].Split(';');

            //Todos los datos pasan a ser 0.
            columnasLinea[0] = 0.ToString();
            columnasLinea[1] = 0.ToString();
            columnasLinea[2] = 0.ToString();
            columnasLinea[3] = 0.ToString();
            columnasLinea[4] = 0.ToString();

            // Toma los elementos del arreglo columnas (["0", "0", "0"]) y los une en una sola cadena, separándolos con el punto y coma ("0;0;0").
            lineasArchivo[0] = string.Join(";", columnasLinea);

            // Sobreescribir el archivo, modificar los datos
            File.WriteAllLines(rutaArchivo, lineasArchivo);
        }
    }
}

