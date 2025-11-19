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
    public partial class frmResultado : Form
    {

        string[] vectorResultadosPartida;
        clsSonidosNAudio objetoSonidos = new clsSonidosNAudio();
        clsArchivoEstadisticas objetoArchivoEstadisticas = new clsArchivoEstadisticas("./estadisticas.txt");

        public frmResultado(string[] resultadosPartida)
        {
            InitializeComponent();

            pictureBoxMillon.Visible = false;

            if (resultadosPartida[5] == "Ganaste")
            {
                switch (Convert.ToInt32(resultadosPartida[0]))
                {
                    case 50000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste50.png");
                        break;
                    case 100000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste100.png");
                        break;
                    case 150000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste150.png");
                        break;
                    case 200000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste200.png");
                        break;
                    case 250000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste250.png");
                        break;
                    case 300000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste300.png");
                        break;
                    case 350000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste350.png");
                        break;
                    case 400000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste400.png");
                        break;
                    case 450000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste450.png");
                        break;
                    case 500000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste500.png");
                        break;
                    case 550000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste550.png");
                        break;
                    case 600000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste600.png");
                        break;
                    case 650000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste650.png");
                        break;
                    case 700000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste700.png");
                        break;
                    case 750000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste750.png");
                        break;
                    case 800000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste800.png");
                        break;
                    case 850000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste850.png");
                        break;
                    case 900000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste900.png");
                        break;
                    case 950000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganaste950.png");
                        break;
                    case 1000000: 
                        pictureBoxMensaje.Image = Image.FromFile("./imagenes/ganasteMillon.png");
                        break;
                }  
            } 
            else
            {
                pictureBoxMensaje.Image = Image.FromFile("./imagenes/perdiste.png");
            }

            vectorResultadosPartida = resultadosPartida;
        }

        private void frmResultado_Load(object sender, EventArgs e)
        {
            // Establecer tamaño fijo
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Size = new Size(1024, 768); // Tamaño deseado
            this.AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
        }

        private void frmResultado_Shown(object sender, EventArgs e)
        {
            if (Convert.ToInt32(vectorResultadosPartida[0]) > 0)
            {

                if (Convert.ToInt32(vectorResultadosPartida[0]) == 1000000)
                {
                    pictureBoxMensaje.Location = new Point(62, 12);
                    pictureBoxMensaje.Size = new Size(884, 246);
                    objetoSonidos.reproducir("./sonidos/partida ganada millon.mp3", 0, volumen: 15);
                    objetoSonidos.reproducir("./sonidos/aplausos.mp3", 1, volumen: 15);
                    pictureBoxMillon.Visible = true;
                }
                else
                {
                    objetoSonidos.reproducir("./sonidos/partida ganada.mp3", 0);
                    pictureBoxMillon.Visible = false;
                }
            }
            else
            {
                objetoSonidos.reproducir("./sonidos/partida perdida.mp3", 0, volumen: 70);
            }
        }

        public int[] calcularEstadisticas(int dineroSalvadoPartida, int dineroNoSalvadoPartida, int ganoPartida, int perdioPartida, int millonesGanados)
        {

            /*
                Función para calcular estadísticas. Toma los datos de una partida y los suma a los datos extraidos del archivo de estadisticas.
                Devuelve un vector con los datos actualizados.
            */

            string[] columnasArchivo = objetoArchivoEstadisticas.leerColumnasArchivo();

            int dineroSalvadoAcumulado = Convert.ToInt32(columnasArchivo[0]) + dineroSalvadoPartida;
            int dineroNoSalvadoAcumulado = Convert.ToInt32(columnasArchivo[1]) + dineroNoSalvadoPartida;
            int contadorPartidasGanadas = Convert.ToInt32(columnasArchivo[2]) + ganoPartida;
            int contadorPartidasPerdidas = Convert.ToInt32(columnasArchivo[3]) + perdioPartida;
            int contadorMillonesGanados = Convert.ToInt32(columnasArchivo[4]) + millonesGanados;

            int[] datosActualizados = { dineroSalvadoAcumulado, dineroNoSalvadoAcumulado, contadorPartidasGanadas, contadorPartidasPerdidas, contadorMillonesGanados};

            return datosActualizados;
        }

        public async Task esperarAlSonido(string rutaSonido, int espera, double inicio)
        {
            objetoSonidos.reproducir(rutaSonido, inicio);
            await Task.Delay(espera);
        }

        private async void buttonGuardarYVolver_Click(object sender, EventArgs e)
        {
            await esperarAlSonido("./sonidos/boton.mp3", 200, 0.1);

            int[] datosActualizados = calcularEstadisticas(Convert.ToInt32(vectorResultadosPartida[0]), Convert.ToInt32(vectorResultadosPartida[1]), Convert.ToInt32(vectorResultadosPartida[2]), Convert.ToInt32(vectorResultadosPartida[3]), Convert.ToInt32(vectorResultadosPartida[4]));

            try
            {
                objetoArchivoEstadisticas.modificarArchivo(datosActualizados[0], datosActualizados[1], datosActualizados[2], datosActualizados[3], datosActualizados[4]);
            } catch (Exception ex)
            {
                MessageBox.Show("Hubo un error al cargar las estadísticas.");
            }


            objetoSonidos.detenerEfectosDeSonido();

            // Crear una instancia de frmMenuPrincipal
            frmMenuPrincipal formularioMenuPrincipal = new frmMenuPrincipal();

            // Suscribirse al evento FormClosed del frmMenuPrincipal para cerrar la aplicación al cerrarse este formulario
            formularioMenuPrincipal.FormClosed += (s, args) => this.Close();

            // Mostrar el frmMenuPrincipal
            formularioMenuPrincipal.Show();

            // Cerrar el formularioResultado
            this.Hide();
        }
    }
}
