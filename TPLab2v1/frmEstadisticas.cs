using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TPLab2v1
{
    public partial class frmEstadisticas : Form
    {
        public frmEstadisticas()
        {
            InitializeComponent();
        }

        clsArchivoEstadisticas objetoArchivoEstadisticas = new clsArchivoEstadisticas("./estadisticas.txt");
        clsSonidosNAudio objetoSonidos = new clsSonidosNAudio();

        private void frmEstadisticas_Load(object sender, EventArgs e)
        {
            // Establecer tamaño fijo
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Size = new Size(1024, 768); // Tamaño deseado
            this.AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            mostrarDatos();
        }

        private void frmEstadisticas_Shown(object sender, EventArgs e)
        {
            objetoSonidos.reproducir("./sonidos/fondo estadisticas.mp3", 0.3, repetir: true);
        }

        public void mostrarDatos()
        {
            /*
                Proceso que muestra los datos del archivo estadísticas 
            */

            string[] columnasArchivo = objetoArchivoEstadisticas.leerColumnasArchivo();
            labelDineroSalvadoAcumulado.Text = $"Dinero salvado acumulado: ${columnasArchivo[0]}";
            labelDineroNoSalvadoAcumulado.Text = $"Dinero no salvado acumulado: ${columnasArchivo[1]}";
            labelPartidasGanadas.Text = $"Cantidad de partidas ganadas: {columnasArchivo[2]}";
            labelPartidasPerdidas.Text = $"Cantidad de partidas perdidas: {columnasArchivo[3]}";
            labelMillonesGanados.Text = $"Veces que ganaste el millón: {columnasArchivo[4]}";

            int partidasGanadas = Convert.ToInt32(columnasArchivo[2]);
            int partidasPerdidas = Convert.ToInt32(columnasArchivo[3]);
            int partidasJugadas = partidasGanadas + partidasPerdidas;

            labelPartidasJugadas.Text = $"Cantidad de partidas jugadas: {partidasJugadas}";
        }

        private void buttonBorrarDatos_Click(object sender, EventArgs e)
        {
            objetoSonidos.reproducir("./sonidos/boton.mp3", 0.1);

            DialogResult resultadoMensaje = MessageBox.Show("¿Estás seguro de que deseas borrar todos tus datos?\nEsta acción es IRREVERSIBLE, perderás todo tu progreso actual.", "Borrar todos mis datos", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);

            if (resultadoMensaje == DialogResult.Yes)
            {
                objetoArchivoEstadisticas.borrarTodosLosDatos();
                mostrarDatos();
            }
        }

        private void buttonSalir_Click(object sender, EventArgs e)
        {
            objetoSonidos.reproducir("./sonidos/boton.mp3", 0.1);

            objetoSonidos.detenerMusica();

            //Instanciamos un objeto del la clase frmMenuPrincipal
            frmMenuPrincipal formularioMenuPrincipal = new frmMenuPrincipal();

            // Suscribirse al evento FormClosed del formularioMenu para cerrar la aplicación al cerrarse este formulario
            formularioMenuPrincipal.FormClosed += (s, args) => this.Close();

            //Mostramos el frmMenuPrincipal
            formularioMenuPrincipal.Show();

            // Ocultamos el formulario de la partida, es decir, el Form1
            this.Hide();
        }

    }
}
