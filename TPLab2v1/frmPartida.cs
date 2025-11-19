using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TPLab2v1.Properties;
//using WMPLib; // Se usabba esto para los sonidos
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;


namespace TPLab2v1
{
    public partial class frmPartida : Form
    {
        public frmPartida()
        {
            InitializeComponent();
        }

        //Variables globales con respecto al dinero
        int montoTotal = 1000000;
        int montoParcial = 0;
        int dineroSalvado = 0;
        int dineroPerdido = 0;

        //Otras variables globales
        int contadorNivelActual = 1;
        int tiempoRestante;
        int indicePreguntaSeleccionada;
        bool dineroNoDistribuido = false;
        //public WindowsMediaPlayer sonido;

        //Tipografías
        Font tipografiaNivel = new Font("Segoe UI Semibold", 18, FontStyle.Regular);
        Font tipografiaTiempo = new Font("Segoe UI", 30, FontStyle.Bold);
        Font tipografiaPregunta = new Font("Segoe UI", 30, FontStyle.Bold);
        Font tipografiaRespuestas = new Font("Segoe UI Semibold", 18, FontStyle.Regular);
        Font tipografiaInformacion = new Font("Segoe UI Semibold", 20.25f, FontStyle.Regular);
        Font tipografiaNuds = new Font("Segoe UI Semibold", 20.25f, FontStyle.Regular);
        Font tipografiaBotones = new Font("Segoe UI Semibold", 18, FontStyle.Regular);

        //Colores
        Color colorCeleste = Color.FromArgb(139, 200, 255);
        Color colorRojo = Color.FromArgb(255, 47, 121);
        Color colorVerde = Color.FromArgb(0, 242, 109);

        //Objetos
        clsPreguntas objetoPreguntas = new clsPreguntas();
        clsSonidosNAudio objetoSonidos = new clsSonidosNAudio();
        clsArchivoEstadisticas objetoArchivoEstadisticas = new clsArchivoEstadisticas("./estadisticas.txt");

        private void Form1_Load(object sender, EventArgs e)
        {
            // Establecer tamaño fijo
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Size = new Size(1024, 768); // Tamaño deseado
            this.AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // Propiedades por defecto de los Numeric Up Down
            ConfigurarNumericUpDown(numericUpDownRespuestaA);
            ConfigurarNumericUpDown(numericUpDownRespuestaB);
            ConfigurarNumericUpDown(numericUpDownRespuestaC);
            ConfigurarNumericUpDown(numericUpDownRespuestaD);

            //Detenemos los efectos de sonido
            //objetoSonidos.detenerEfectosDeSonido();
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            // Cuando el formulario se MUESTRE, se ejecutará lo siguiente:

            iniciarTiempo(timerTiempo);
            establecerControlesAlIniciarPregunta();
            elegirPregunta();
        }

        public void ConfigurarNumericUpDown(NumericUpDown numericUpDown)
        {
            // Mínimo, máximo, incremento
            numericUpDown.Minimum = 0;
            numericUpDown.Maximum = montoTotal;
            numericUpDown.Increment = 50000;

            // Establece el control como solo lectura
            numericUpDown.ReadOnly = true;

            // Desactiva el cambio de valor mediante la rueda del mouse
            numericUpDown.MouseWheel += (s, e) => ((HandledMouseEventArgs)e).Handled = true;
        }

        public void iniciarTiempo(Timer timer)
        {
            /*
                Proceso que inicia el tiempo que tiene el ususario para responder
            */

            // Asignar la velocidad en que se ejecuta un "tick" (un pulso de reloj por así decirlo)
            timer.Interval = 1000; // 1000 milisegundos -> 1 segundo

            // Iniciar el Timer
            timer.Start();

            // Asignar tiempo que el ususario tiene para responder
            tiempoRestante = 25; 
        }

        private void tiempo_Tick(object sender, EventArgs e)
        {
            /*
                Proceso que se ejecuta cada vez que el tiempo cambia.
            */

            if (tiempoRestante > 0)
            {
                tiempoRestante = tiempoRestante - 1;

                labelTiempo.Text = tiempoRestante.ToString(); // Actualizar el Label

                if (tiempoRestante <= 10)
                {
                    labelTiempo.ForeColor = colorRojo;
                }
            }
            else
            {
                timerTiempo.Stop();

                dineroSalvado = calcularDineroSalvado(indicePreguntaSeleccionada);
                dineroPerdido = montoTotal - dineroSalvado;
                montoTotal = dineroSalvado;

                //Actualizar controles
                establecerControlesAlFinalizarPregunta(indicePreguntaSeleccionada, dineroPerdido, dineroSalvado);
            }
        }

        public void elegirPregunta()
        {
            /*
                Proceso que elige una pregunta de manera aleatoria, reordena sus respuestas de manera aleatoria, y muestra todo. 
                Todo se hace en base al nivel actual en el que está el jugador. 
            */

            // Obtenemos todas las preguntas por nivel
            List<clsPregunta> preguntasPorNivel = objetoPreguntas.obtenerPreguntasPorNivel(contadorNivelActual);

            //Obtenemos una pregunta aleatoria de ese nivel
            clsPregunta preguntaSeleccionada = objetoPreguntas.obtenerPreguntaAleatoria(preguntasPorNivel);

            //Obtenemos las respuestas de la pregunta y las almacenamos en un vector tipo string
            string[] respuestasOrdenOriginal = preguntaSeleccionada.opciones.ToArray();

            //Desordenamos las respuestas de forma aleatoria y las almacenamos en un vector tipo string
            string[] respuestasDesordenadas = objetoPreguntas.desordenarVectorAleatoriamente(respuestasOrdenOriginal);

            //Mostramos la pregunta
            labelPregunta.Text = preguntaSeleccionada.pregunta;

            //Mostramos las respuestas de la pregunta, de forma desordenada
            labelRespuestaA.Text = respuestasDesordenadas[0];
            labelRespuestaB.Text = respuestasDesordenadas[1];
            labelRespuestaC.Text = respuestasDesordenadas[2];
            labelRespuestaD.Text = respuestasDesordenadas[3];

            //Necesitamos el índice de la pregunta seleccionada para, luego, calcular el dinero salvado
            indicePreguntaSeleccionada = objetoPreguntas.listaPreguntas.IndexOf(preguntaSeleccionada);

            objetoSonidos.reproducir("./sonidos/fondo partida.mp3", 79);
        }

        public void bloquearCasillaRestante()
        {
            /*
                Proceso que, en caso de que haya seleccionado 3 NumericUpDowns, bloquea el numericUpDown restante.
                Esto sirve para que el jugador solo pueda apostar en un máximo de 3 NumericUpdDowns y no en los 4.
            */

            int valorNudA = Convert.ToInt32(numericUpDownRespuestaA.Value);
            int valorNudB = Convert.ToInt32(numericUpDownRespuestaB.Value);
            int valorNudC = Convert.ToInt32(numericUpDownRespuestaC.Value);
            int valorNudD = Convert.ToInt32(numericUpDownRespuestaD.Value);

            if(valorNudA == 0 && (valorNudB > 0 && valorNudC > 0 && valorNudD > 0))
            {
                numericUpDownRespuestaA.Enabled = false;
            } else
            {
                numericUpDownRespuestaA.Enabled = true;
            }

            if (valorNudB == 0 && (valorNudA > 0 && valorNudC > 0 && valorNudD > 0))
            {
                numericUpDownRespuestaB.Enabled = false;
            } else
            {
                numericUpDownRespuestaB.Enabled = true;
            }

            if (valorNudC == 0 && (valorNudA > 0 && valorNudB > 0 && valorNudD > 0))
            {
                numericUpDownRespuestaC.Enabled = false;
            } else
            {
                numericUpDownRespuestaC.Enabled = true;
            }

            if (valorNudD == 0 && (valorNudA > 0 && valorNudB > 0 && valorNudC > 0))
            {
                numericUpDownRespuestaD.Enabled = false;
            } else
            {
                numericUpDownRespuestaD.Enabled = true;
            }
        }

        public void restringirApuesta()
        {
            /*
                Proceso que le impide al usuario superar su monto total a la hora de apostar el dinero.
            */

            int valorNudA = Convert.ToInt32(numericUpDownRespuestaA.Value);
            int valorNudB = Convert.ToInt32(numericUpDownRespuestaB.Value);
            int valorNudC = Convert.ToInt32(numericUpDownRespuestaC.Value);
            int valorNudD = Convert.ToInt32(numericUpDownRespuestaD.Value);

            /* 
                Calcular cuánto puede aumentar cada NumericUpDown
                teniendo en cuenta el dinero ya apostado en los otros.

                Si por ejemplo ya apostaste 600,000 entre tres NumericUpDown, 
                el cuarto solo podrá apostar hasta 400,000
            */

            // Para NumericUpDown A, su máximo será:
            // montoTotal - (lo apostado en B + C + D)
            numericUpDownRespuestaA.Maximum = montoTotal - (valorNudB + valorNudC + valorNudD);

            // Para NumericUpDown B, su máximo será:
            // montoTotal - (lo apostado en A + C + D) 
            numericUpDownRespuestaB.Maximum = montoTotal - (valorNudA + valorNudC + valorNudD);

            // Para NumericUpDown C, su máximo será:
            // montoTotal - (lo apostado en A + B + D)
            numericUpDownRespuestaC.Maximum = montoTotal - (valorNudA + valorNudB + valorNudD);

            // Para NumericUpDown D, su máximo será:
            // montoTotal - (lo apostado en A + B + C)   
            numericUpDownRespuestaD.Maximum = montoTotal - (valorNudA + valorNudB + valorNudC);
        }

        public void calcularMontoParcial() 
        {
            /* Proceso que calcula el dinero que el jugador va ingresando */

            int valorNudA = Convert.ToInt32(numericUpDownRespuestaA.Value);
            int valorNudB = Convert.ToInt32(numericUpDownRespuestaB.Value);
            int valorNudC = Convert.ToInt32(numericUpDownRespuestaC.Value);
            int valorNudD = Convert.ToInt32(numericUpDownRespuestaD.Value);

            montoParcial = valorNudA + valorNudB + valorNudC + valorNudD;

            labelInformacion2.Text = "$" + montoParcial.ToString() + " / " + "$" + montoTotal.ToString();
        }

        public int calcularDineroSalvado(int indicePreguntaSeleccionada)
        {
            /*
                Función que calcula el dinero salvado por pregunta
            */

            string respuestaCorrecta = objetoPreguntas.listaPreguntas[indicePreguntaSeleccionada].respuestaCorrecta;

            int nuevoMontoTotal = montoTotal;

            if (montoParcial != montoTotal)
            {
                /* 
                    En caso de que el jugador no haya terminado de apostar todo el dinero,
                    perderá todo su monto.
                */
                nuevoMontoTotal = 0;
                dineroNoDistribuido = true;
            } else
            {
                dineroNoDistribuido = false;
                if (labelRespuestaA.Text != respuestaCorrecta)
                {
                    nuevoMontoTotal = nuevoMontoTotal - Convert.ToInt32(numericUpDownRespuestaA.Value);
                }

                if (labelRespuestaB.Text != respuestaCorrecta)
                {
                    nuevoMontoTotal = nuevoMontoTotal - Convert.ToInt32(numericUpDownRespuestaB.Value);
                }

                if (labelRespuestaC.Text != respuestaCorrecta)
                {
                    nuevoMontoTotal = nuevoMontoTotal - Convert.ToInt32(numericUpDownRespuestaC.Value);
                }

                if (labelRespuestaD.Text != respuestaCorrecta)
                {
                    nuevoMontoTotal = nuevoMontoTotal - Convert.ToInt32(numericUpDownRespuestaD.Value);
                }
            }

            return nuevoMontoTotal;
        }

        public void establecerControlesAlIniciarPregunta()
        {
            /*
                Proceso que establece los controles al iniciar una nueva pregunta. 
            */

            //Tiempo visible
            labelTiempo.Visible = true;

            //Imágenes de compuertas
            cargarImagenesCompuertas(numericUpDownRespuestaA, pictureBoxRespuestaA);
            cargarImagenesCompuertas(numericUpDownRespuestaB, pictureBoxRespuestaB);
            cargarImagenesCompuertas(numericUpDownRespuestaC, pictureBoxRespuestaC);
            cargarImagenesCompuertas(numericUpDownRespuestaD, pictureBoxRespuestaD);

            //Tipografía
            labelNivel.Font = tipografiaNivel;
            labelPregunta.Font = tipografiaPregunta;
            labelRespuestaA.Font = tipografiaRespuestas;
            labelRespuestaB.Font = tipografiaRespuestas;
            labelRespuestaC.Font = tipografiaRespuestas;
            labelRespuestaD.Font = tipografiaRespuestas;
            labelInformacion1.Font = tipografiaInformacion;
            labelInformacion2.Font = tipografiaInformacion;
            labelTiempo.Font = tipografiaTiempo;
            numericUpDownRespuestaA.Font = tipografiaNuds;
            numericUpDownRespuestaB.Font = tipografiaNuds;
            numericUpDownRespuestaC.Font = tipografiaNuds;
            numericUpDownRespuestaD.Font = tipografiaNuds;
            buttonSalir.Font = tipografiaBotones;
            buttonSiguiente.Font = tipografiaBotones;
            
            //Colores
            labelTiempo.ForeColor = colorCeleste;
            buttonSiguiente.BackColor = Color.White;
            numericUpDownRespuestaA.BackColor = Color.White;
            numericUpDownRespuestaB.BackColor = Color.White;
            numericUpDownRespuestaC.BackColor = Color.White;
            numericUpDownRespuestaD.BackColor = Color.White;
            labelRespuestaA.ForeColor = colorCeleste;
            labelRespuestaB.ForeColor = colorCeleste;
            labelRespuestaC.ForeColor = colorCeleste;
            labelRespuestaD.ForeColor = colorCeleste;
            labelInformacion1.ForeColor = colorCeleste;

            //Activar los numeric up downs
            numericUpDownRespuestaA.Enabled = true;
            numericUpDownRespuestaB.Enabled = true;
            numericUpDownRespuestaC.Enabled = true;
            numericUpDownRespuestaD.Enabled = true;

            //Resetar los máximos de los numeric up down
            numericUpDownRespuestaA.Maximum = montoTotal;
            numericUpDownRespuestaB.Maximum = montoTotal;
            numericUpDownRespuestaC.Maximum = montoTotal;
            numericUpDownRespuestaD.Maximum = montoTotal;

            //Poner los numeric Up Down en 0
            numericUpDownRespuestaA.Value = 0;
            numericUpDownRespuestaB.Value = 0;
            numericUpDownRespuestaC.Value = 0;
            numericUpDownRespuestaD.Value = 0;

            //Actualizar los label info
            labelInformacion1.Text = "Dinero apostado:";
            labelInformacion2.Text = "$" + montoParcial.ToString() + " / " + "$" + montoTotal.ToString();
            labelNivel.Text = "Nivel: " + contadorNivelActual.ToString() + " / 7";
            labelTiempo.Text = "25";

            //Actualizar el botón siguiente
            buttonSiguiente.Enabled = false;
        }

        private void labelInformacion2_TextChanged(object sender, EventArgs e)
        {
            /*
                Cuando cambia el texto del labelInformacion2, sus colores cambian.
            */

            if ((montoParcial < montoTotal) && (montoTotal > 0))
            {
                labelInformacion2.ForeColor = Color.LightGray;
            }
            else
            {
                labelInformacion2.ForeColor = colorCeleste;
            }
        }

        public void establecerControlesAlFinalizarPregunta(int indice, int dineroPerdido, int dineroSalvado)
        {
            /*
                Proceso que actualiza los controles. Se usa cuando el tiempo llega a 0.
            */

            labelTiempo.Visible = false;

            numericUpDownRespuestaA.Enabled = false;
            numericUpDownRespuestaB.Enabled = false;
            numericUpDownRespuestaC.Enabled = false;
            numericUpDownRespuestaD.Enabled = false;

            int valorNudA = Convert.ToInt32(numericUpDownRespuestaA.Value);
            int valorNudB = Convert.ToInt32(numericUpDownRespuestaB.Value);
            int valorNudC = Convert.ToInt32(numericUpDownRespuestaC.Value);
            int valorNudD = Convert.ToInt32(numericUpDownRespuestaD.Value);

            string respuestaCorrecta = objetoPreguntas.listaPreguntas[indice].respuestaCorrecta;

            //En caso de que no se haya distribuido todo el dinero
            if (dineroNoDistribuido) {

                labelRespuestaA.ForeColor = colorCeleste;
                labelRespuestaB.ForeColor = colorCeleste;
                labelRespuestaC.ForeColor = colorCeleste;
                labelRespuestaD.ForeColor = colorCeleste;

                labelInformacion1.Text = "¡No distribuiste todo el dinero de tu monto!";
                labelInformacion2.Text = "Perdiste: $" + dineroPerdido;
                buttonSiguiente.BackColor = colorRojo;

            }
            //En caso de que sí se haya distribuido todo el dinero
            else
            {
                labelInformacion1.Text = "Salvaste: $" + dineroSalvado;
                labelInformacion2.Text = "Perdiste: $" + dineroPerdido;

                if (labelRespuestaA.Text != respuestaCorrecta)
                {
                    labelRespuestaA.ForeColor = colorRojo;

                    pictureBoxRespuestaA.Image = Image.FromFile("./imagenes/Compuerta22.png");
                }
                else if (labelRespuestaA.Text == respuestaCorrecta)
                {
                    labelRespuestaA.ForeColor = colorVerde;                
                }

                if (labelRespuestaB.Text != respuestaCorrecta)
                {
                    labelRespuestaB.ForeColor = colorRojo;

                    pictureBoxRespuestaB.Image = Image.FromFile("./imagenes/Compuerta22.png");

                }
                else if (labelRespuestaB.Text == respuestaCorrecta)
                {
                    labelRespuestaB.ForeColor = colorVerde;
                }

                if (labelRespuestaC.Text != respuestaCorrecta)
                {
                    labelRespuestaC.ForeColor = colorRojo;
                    pictureBoxRespuestaC.Image = Image.FromFile("./imagenes/Compuerta22.png");

                }
                else if (labelRespuestaC.Text == respuestaCorrecta)
                {
                    labelRespuestaC.ForeColor = colorVerde;
                }

                if (labelRespuestaD.Text != respuestaCorrecta)
                {
                    labelRespuestaD.ForeColor = colorRojo;


                    pictureBoxRespuestaD.Image = Image.FromFile("./imagenes/Compuerta22.png");

                }
                else if (labelRespuestaD.Text == respuestaCorrecta)
                {
                    labelRespuestaD.ForeColor = colorVerde;
                }

                objetoSonidos.reproducir("./sonidos/compuerta.mp3", 0);

                /*
                    En caso de que se haya distribuido todo el dinero (estamos en el else), y en caso de que haya dinero en alguna de las respuestas incorrectas, que se ejecute el sonido de dinero cayendo
                */
                if ((labelRespuestaA.Text != respuestaCorrecta && valorNudA > 0) || (labelRespuestaB.Text != respuestaCorrecta && valorNudB > 0) || (labelRespuestaC.Text != respuestaCorrecta && valorNudC > 0) || (labelRespuestaD.Text != respuestaCorrecta && valorNudD > 0))
                {                
                    objetoSonidos.reproducir("./sonidos/caida dinero.mp3", 0.1, volumen: 40);
                }
            }

            labelInformacion1.ForeColor = colorVerde;
            labelInformacion2.ForeColor = colorRojo;

            buttonSiguiente.Enabled = true;

            if (contadorNivelActual == 7 || montoTotal == 0)
            {
                buttonSiguiente.Text = "Resultado";
            }

            if (montoTotal > 0)
            {
                objetoSonidos.reproducir("./sonidos/acierto.mp3", 0);

                if (montoTotal == 1000000 && contadorNivelActual == 7)
                {
                    buttonSiguiente.BackColor = Color.Gold;
                }
                else
                {
                    buttonSiguiente.BackColor = colorVerde;
                }
            }
            else if(montoTotal == 0)
            {
                objetoSonidos.reproducir("./sonidos/fallo.mp3", 0);
                buttonSiguiente.BackColor = colorRojo;
            }
        }

        public string determinarResultadoPartida()
        {
            /*
                Proceso que determina si el jugador ganó o perdió la partida.
             
                Si el tiempo es 0 Y el dinero es 0, perdió la partida, da lo mismo el nivel.
                Si está en el nivel 7, y el tiempo es 0, y el dinero es > 0, ahí ganó.
            */

            int dineroSalvadoPartida = montoTotal;
            int dineroNoSalvadoPartida = 1000000 - montoTotal;
            int ganoPartida;
            int perdioPartida;
            int millonesGanados;

            if (montoTotal > 0)
            {
                ganoPartida = 1;
                perdioPartida = 0;

                if(montoTotal == 1000000)
                {
                    millonesGanados = 1;
                } else
                {
                    millonesGanados = 0;
                }
            }
            else
            {
                ganoPartida = 0;
                perdioPartida = 1;
                millonesGanados = 0;
            }

            string resultado = "";

            if (dineroSalvadoPartida == 0)
            {
                resultado = "Perdiste";

                string[] resultadosPartida = { dineroSalvadoPartida.ToString(), dineroNoSalvadoPartida.ToString(), ganoPartida.ToString(), perdioPartida.ToString(), millonesGanados.ToString(), resultado };

                objetoSonidos.detenerMusica();

                // Crear una instancia de frmMResultado
                frmResultado formularioResultado = new frmResultado(resultadosPartida);

                // Suscribe al evento FormClosed para cerrar el formularioPartida cuando el formularioResultado se cierre
                formularioResultado.FormClosed += (s, args) => this.Close();

                // Muestra la ventana de frmResultado
                formularioResultado.Show();

                // Oculta el Form1
                this.Hide();

            } else if (dineroSalvadoPartida > 0 && contadorNivelActual == 7)
            {
                resultado = "Ganaste";

                string[] resultadosPartida = { dineroSalvadoPartida.ToString(), dineroNoSalvadoPartida.ToString(), ganoPartida.ToString(), perdioPartida.ToString(), millonesGanados.ToString(), resultado };

                objetoSonidos.detenerMusica();

                // Crear una instancia de frmMResultado
                frmResultado formularioResultado = new frmResultado(resultadosPartida);

                // Suscribe al evento FormClosed para cerrar el formularioPartida cuando el formularioResultado se cierre
                formularioResultado.FormClosed += (s, args) => this.Close();

                // Muestra la ventana de frmResultado
                formularioResultado.Show();

                // Oculta el Form1
                this.Hide();
            }
            return resultado;
        }

        public void cargarImagenesCompuertas(NumericUpDown numericUpDown, PictureBox pictureBox)
        {
            /*
                Proceso que carga las imágenes de las compuertas. 
                No carga las imágenes de las compuertas abiertas, esas se cargan en establecerControlesAlFinalizarPregunta()
            */

            if (tiempoRestante != 0)
            {
                /*
                    Divide el valor de numericUpDown por 50000 y le suma 1 para obtener el número correspondiente de la imagen 
                    (por ejemplo, si numericUpDown.Value es 50000, el imageNumber será 2, y así sucesivamente). Se suma uno ya
                    que la primera imagen es la 2, por lo que el resto está 1 desfasado. 
                */
                int numeroImagen = Convert.ToInt32(numericUpDown.Value) / 50000 + 1;

                if (numeroImagen >= 1 && numeroImagen <= 21)
                {
                    string rutaImagen = $"./imagenes/Compuerta{numeroImagen}.png";
                    pictureBox.Image = Image.FromFile(rutaImagen);
                }
            }
        }

        private void numericUpDownRespuestaB_ValueChanged(object sender, EventArgs e)
        {
            calcularMontoParcial();
            bloquearCasillaRestante();
            cargarImagenesCompuertas(numericUpDownRespuestaB, pictureBoxRespuestaB);
        }

        private void numericUpDownRespuestaC_ValueChanged(object sender, EventArgs e)
        {
            calcularMontoParcial();
            bloquearCasillaRestante();
            restringirApuesta();
            cargarImagenesCompuertas(numericUpDownRespuestaC, pictureBoxRespuestaC);
        }

        private void numericUpDownRespuestaD_ValueChanged(object sender, EventArgs e)
        {
            calcularMontoParcial();
            bloquearCasillaRestante();
            cargarImagenesCompuertas(numericUpDownRespuestaD, pictureBoxRespuestaD);
        }

        private void numericUpDownRespuestaA_ValueChanged(object sender, EventArgs e)
        {
            calcularMontoParcial();
            bloquearCasillaRestante();
            cargarImagenesCompuertas(numericUpDownRespuestaA, pictureBoxRespuestaA);
        }

        private void numericUpDownRespuestaA_MouseUp(object sender, MouseEventArgs e)
        {
            restringirApuesta();
        }

        private void numericUpDownRespuestaB_MouseUp(object sender, MouseEventArgs e)
        {
            restringirApuesta();
        }

        private void numericUpDownRespuestaC_MouseUp(object sender, MouseEventArgs e)
        {
            restringirApuesta();
        }

        private void numericUpDownRespuestaD_MouseUp(object sender, MouseEventArgs e)
        {
            restringirApuesta();
        }

        public async Task esperarAlSonido(string rutaSonido, int espera, double inicio)
        {
            /*
                Proceso que sirve para que no se realice una acción hasta que se ejecute un sonido.
            */
            objetoSonidos.reproducir(rutaSonido, inicio);
            await Task.Delay(espera); //Hace que el método espere el tiempo especificado en el parámetro espera, que está en milisegundos
        }

        private async void buttonSiguiente_Click(object sender, EventArgs e)
        {
            await esperarAlSonido("./sonidos/boton.mp3", 200, 0.1);

            objetoSonidos.detenerEfectosDeSonido();

            //Determinar si el jugador ganó o perdió la partida
            string resultadoPartida = determinarResultadoPartida();

            if(resultadoPartida != "Perdiste" && resultadoPartida != "Ganaste")
            {
                // Actualizar el contador nivel actual
                contadorNivelActual += 1;

                //Reiniciar el tiempo restante
                tiempoRestante = 25;

                //Iniciar Timer
                iniciarTiempo(timerTiempo);

                //Actualizamos los controles
                establecerControlesAlIniciarPregunta();

                //Elegimos una nueva pregunta
                elegirPregunta();
            }
        }

        private void buttonSalir_Click(object sender, EventArgs e)
        {
            objetoSonidos.reproducir("./sonidos/boton.mp3", 0.1);

            DialogResult resultadoMensaje = MessageBox.Show("¿Estás seguro de que deseas salir?\nSi abandonas ahora, todo el progreso de la partida se perderá, y se contará como una derrota.", "Salir de la partida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            
            if (resultadoMensaje == DialogResult.Yes)
            {
                
                string[] columnasArchivo = objetoArchivoEstadisticas.leerColumnasArchivo();

                int dineroSalvadoAcumulado = Convert.ToInt32(columnasArchivo[0]) + 0;
                int dineroNoSalvadoAcumulado = Convert.ToInt32(columnasArchivo[1]) + 1000000;
                int contadorPartidasGanadas = Convert.ToInt32(columnasArchivo[2]) + 0;
                int contadorPartidasPerdidas = Convert.ToInt32(columnasArchivo[3]) + 1;
                int contadorMillonesGanados = Convert.ToInt32(columnasArchivo[4]) + 0;

                objetoArchivoEstadisticas.modificarArchivo(dineroSalvadoAcumulado, dineroNoSalvadoAcumulado, contadorPartidasGanadas, contadorPartidasPerdidas, contadorMillonesGanados);
             

                objetoSonidos.detenerMusica();

                /* Esto soluciona el problema de que el sonido de perdiste o ganaste se seguía esuchando al salir al menú y a veces hasta se repetía en bucle durante la partida */

                    //Detenemos los efectos de sonido
                objetoSonidos.detenerEfectosDeSonido();
                    //Detenemos el timer
                timerTiempo.Stop();
                    //Reasignamos el tiempo a 25
                tiempoRestante = 25;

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

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            /*
                Esto permite que el juego cuente como derrota en caso de que cierres el formulario mintrás visualizás el FORM1
            */

            // Verifica si el formulario está siendo cerrado por el jugador (y no por otro proceso)
            if (this.Visible) // Si Form1 está visible, es el formulario activo
            {
                // Ejecuta el código de estadísticas cuando Form1 se cierre
                string[] columnasArchivo = objetoArchivoEstadisticas.leerColumnasArchivo();

                int dineroSalvadoAcumulado = Convert.ToInt32(columnasArchivo[0]) + 0;
                int dineroNoSalvadoAcumulado = Convert.ToInt32(columnasArchivo[1]) + 1000000;
                int contadorPartidasGanadas = Convert.ToInt32(columnasArchivo[2]) + 0;
                int contadorPartidasPerdidas = Convert.ToInt32(columnasArchivo[3]) + 1;
                int contadorMillonesGanados = Convert.ToInt32(columnasArchivo[4]) + 0;

                objetoArchivoEstadisticas.modificarArchivo(dineroSalvadoAcumulado, dineroNoSalvadoAcumulado, contadorPartidasGanadas, contadorPartidasPerdidas, contadorMillonesGanados);
            }
        }
    }
}
