using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAudio.Wave; // Usamos una librería openSource para .NET llamada NAudio

namespace TPLab2v1
{
    public class clsSonidosNAudio
    {
        /*
            NOTA: Esta clase es una adaptación de la clase clsSonidos,
            pero utiliza la librería NAudio. Esta librería nos evita
            depender de que Windows Media Player esté instalado en la PC.
            Por lo tanto, la lógica es la misma (o muy similar) a la clase
            original clsSonidos.
        */


        // Reproductor de música de fondo
        private IWavePlayer musicaDeFondoPlayer;

        // Lector del archivo de audio para la música de fondo
        private AudioFileReader musicaDeFondoReader;

        // Lista de reproductores para los efectos de sonido
        private List<IWavePlayer> listaEfectosDeSonido;

        // Constructor de la clase
        public clsSonidosNAudio()
        {
            // Inicializa los objetos a valores nulos
            musicaDeFondoPlayer = null;
            musicaDeFondoReader = null;

            // Inicializa la lista para almacenar los efectos de sonido
            listaEfectosDeSonido = new List<IWavePlayer>();
        }

        // Método para reproducir música o efectos de sonido
        public void reproducir(string rutaArchivo, double inicio, int volumen = 30, bool repetir = false)
        {
            // Verifica que el archivo de audio exista
            if (!File.Exists(rutaArchivo))
            {
                // Lanza una excepción si el archivo no se encuentra
                throw new FileNotFoundException("El archivo de audio no se encontró.", rutaArchivo);
            }

            // Si el archivo contiene "fondo" en el nombre, se trata de música de fondo
            if (rutaArchivo.Contains("fondo"))
            {
                // Detiene cualquier música de fondo en reproducción
                detenerMusica();

                // Crea un lector de audio para el archivo especificado
                musicaDeFondoReader = new AudioFileReader(rutaArchivo);

                // Crea un reproductor para la música de fondo
                musicaDeFondoPlayer = new WaveOutEvent();

                // Inicializa el reproductor con el lector de audio
                musicaDeFondoPlayer.Init(musicaDeFondoReader);

                // Ajusta el volumen de la música (escala de 0.0 a 1.0)
                musicaDeFondoReader.Volume = volumen / 100f;

                // Configura el tiempo de inicio de la reproducción
                musicaDeFondoReader.CurrentTime = TimeSpan.FromSeconds(inicio);

                // Inicia la reproducción de la música
                musicaDeFondoPlayer.Play();

                // Si se desea repetir, reinicia la posición al inicio cuando termine
                if (repetir)
                {
                    musicaDeFondoPlayer.PlaybackStopped += (sender, e) =>
                    {
                        if (musicaDeFondoReader != null && musicaDeFondoPlayer != null)
                        {
                            // Reinicia la posición al inicio
                            musicaDeFondoReader.Position = 0;

                            // Reproduce nuevamente
                            musicaDeFondoPlayer.Play();
                        }
                    };
                }
            }
            else // Si no es música de fondo, es un efecto de sonido
            {
                // Crea un lector de audio para el archivo especificado
                var efectoDeSonidoReader = new AudioFileReader(rutaArchivo);

                // Crea un reproductor para el efecto de sonido
                var efectoDeSonidoPlayer = new WaveOutEvent();

                // Inicializa el reproductor con el lector de audio
                efectoDeSonidoPlayer.Init(efectoDeSonidoReader);

                // Ajusta el volumen del efecto de sonido
                efectoDeSonidoReader.Volume = volumen / 100f;

                // Configura el tiempo de inicio de la reproducción
                efectoDeSonidoReader.CurrentTime = TimeSpan.FromSeconds(inicio);

                // Inicia la reproducción del efecto de sonido
                efectoDeSonidoPlayer.Play();

                // Agrega el reproductor a la lista para su manejo posterior
                listaEfectosDeSonido.Add(efectoDeSonidoPlayer);

                // Configura un evento para liberar los recursos cuando termine la reproducción
                efectoDeSonidoPlayer.PlaybackStopped += (sender, e) =>
                {
                    // Libera los recursos del reproductor y del lector
                    efectoDeSonidoPlayer.Dispose();
                    efectoDeSonidoReader.Dispose();
                };
            }
        }

        // Método para detener la música de fondo
        public void detenerMusica()
        {
            // Verifica que los objetos de música de fondo existan
            if (musicaDeFondoPlayer != null && musicaDeFondoReader != null)
            {
                // Detiene la reproducción de la música
                musicaDeFondoPlayer.Stop();

                // Libera los recursos del reproductor y del lector
                musicaDeFondoPlayer.Dispose();
                musicaDeFondoReader.Dispose();

                // Establece los objetos a null para indicar que se han liberado
                musicaDeFondoPlayer = null;
                musicaDeFondoReader = null;
            }
        }

        // Método para detener todos los efectos de sonido en reproducción
        public void detenerEfectosDeSonido()
        {
            // Recorre la lista de reproductores de efectos de sonido
            foreach (var efectoDeSonidoPlayer in listaEfectosDeSonido)
            {
                // Verifica que el reproductor no sea null
                if (efectoDeSonidoPlayer != null)
                {
                    // Detiene la reproducción del efecto de sonido
                    efectoDeSonidoPlayer.Stop();

                    // Libera los recursos del reproductor
                    efectoDeSonidoPlayer.Dispose();
                }
            }

            // Limpia la lista de reproductores después de liberar los recursos
            listaEfectosDeSonido.Clear();
        }
    }
}

