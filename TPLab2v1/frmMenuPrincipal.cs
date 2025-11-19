using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TPLab2v1
{
    public partial class frmMenuPrincipal : Form
    {
        public frmMenuPrincipal()
        {
            InitializeComponent();
        }
        
        clsSonidosNAudio objetoSonidos = new clsSonidosNAudio();

        private void frmMenuPrincipal_Load(object sender, EventArgs e)
        {
            // Establecer tamaño fijo
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Size = new Size(1024, 768); // Tamaño deseado
            this.AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            //objetoSonidos.detenerEfectosDeSonido();
        }

        private void frmMenuPrincipal_Shown(object sender, EventArgs e)
        {
            objetoSonidos.reproducir("./sonidos/fondo menu.mp3", 0.2, repetir: true);
        }

        private async void buttonIniciarPartida_Click(object sender, EventArgs e)
        {
            buttonIniciarPartida.BackColor = Color.Gold;
            buttonIniciarPartida.FlatAppearance.MouseOverBackColor = Color.Gold;

            objetoSonidos.detenerMusica();

            await esperarAlSonido("./sonidos/dinero.mp3", 1200, 0.5);

            // Crear una instancia de formularioPartida
            frmPartida formularioPartida = new frmPartida();

            // Suscribirse al evento FormClosed del formularioPartida para cerrar la aplicación al cerrarse este formulario
            formularioPartida.FormClosed += (s, args) => this.Close();

            // Mostrar el formularioPartida
            formularioPartida.Show();

            // Cerrar el formularioMenu
            this.Hide();
        }

        public async Task esperarAlSonido(string rutaSonido, int espera, double inicio)
        {
            /*
                Proceso que sirve para que no se realice una acción hasta que se ejecute un sonido.
            */
            objetoSonidos.reproducir(rutaSonido, inicio);
            await Task.Delay(espera); //Hace que el método espere el tiempo especificado en el parámetro espera, que está en milisegundos
        }

        private async void buttonSalir_Click(object sender, EventArgs e)
        {
            //El uso de await garantiza que el código no continúe ejecutándose hasta que el sonido se haya reproducido y se haya esperado el tiempo especificado(600 ms).
            await esperarAlSonido("./sonidos/boton.mp3", 400, 0.1);
            this.Close();
        }

        private void buttonInstrucciones_Click(object sender, EventArgs e)
        {
            objetoSonidos.reproducir("./sonidos/boton.mp3", 0.1);

            string mensaje = "¿Cómo jugar?\n\n" +
                              "• En cada nivel, el juego seleccionará una pregunta aleatoria.\n\n" +
                              "• Debes distribuir TODO el dinero del monto en las casillas que creas que tienen la respuesta correcta, de lo contrario perderás todo el dinero.\n\n" +
                              "• Puedes elegir un máximo de 3 respuestas.\n\n" +
                              "• ¡Rápido! Solo tienes 25 segundos para decidir.\n\n" +
                              "• Las preguntas se vuelven más desafiantes a medida que avanzas en el juego.\n\n" +
                              "• Cuando hayas terminado de distribuir el dinero, espera a que termine el tiempo para ver los resultados.\n\n" +
                              "• Para ganar el dinero salvado, necesitas superar con éxito el nivel 7.\n\n" +
                              "• Si decides abandonar la partida, perderás todo tu progreso.";

            string titulo = "Instrucciones del juego";

            MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.None);
        }

        private void buttonEstadisticas_Click(object sender, EventArgs e)
        {
            objetoSonidos.reproducir("./sonidos/boton.mp3", 0.1);

            objetoSonidos.detenerMusica();

            // Crear una instancia de formularioEstadisticas
            frmEstadisticas formularioEstadisticas = new frmEstadisticas();

            // Suscribirse al evento FormClosed del formularioEstadisticas para cerrar la aplicación al cerrarse este formulario
            formularioEstadisticas.FormClosed += (s, args) => this.Close();

            // Mostrar el formularioEstadisticas
            formularioEstadisticas.Show();

            // Cerrar el formularioMenu
            this.Hide();
        }

        private void buttonAcercaDe_Click(object sender, EventArgs e)
        {
            objetoSonidos.reproducir("./sonidos/boton.mp3", 0.1);

            string mensaje = "Versión 1.0.0\n\n" +
                  "Desarolladores:\n" +
                  "    Máximo Padula.\n" +
                  "    Nahuel Scarone.\n" +
                  "    Mía Fistarol.\n" +
                  "    Gianella Barbero.\n" +
                  "    Joaquín Espil.";

            string titulo = "Acerca de";

            MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.None);
        }
    }
}
