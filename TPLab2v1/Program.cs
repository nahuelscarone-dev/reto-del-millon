using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TPLab2v1
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);


            frmMenuPrincipal formularioMenuPrincipal = new frmMenuPrincipal();
            formularioMenuPrincipal.Show();

            // Ejecutar la aplicación con el segundo formulario como principal
            Application.Run(formularioMenuPrincipal);
        }
    }
}
