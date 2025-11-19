using System;
using System.Windows.Forms;

/// <summary>
/// Carrera Universitaria: Ingeniería Informática
/// Curso: Estructura de Datos (INFO-105)
/// Profesor: Alexander Benjamin Curling
/// Proyecto II: Listas Enlanzadas
/// Estudiantes: José Pablo Muñoz Zúñiga, Michael Steven Mora Ceas y Eddy Josue Guadamuz Gonzalez
/// </summary>

namespace ListaSimplementeEnlazadaVideo
{
    /// <summary>
    /// Formulario principal encargado de controlar la reproducción
    /// de canales mediante una lista doblemente enlazada circular.
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// Lista que almacena y gestiona los canales disponibles.
        /// </summary>
        private ListaDobleEnlazadaCircularCanales galeriaCanales;

        /// <summary>
        /// Inicializa el formulario y configura los canales iniciales.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            InicializarCanales();
        }

        /// <summary>
        /// Agrega canales de ejemplo a la lista y reproduce el primero.
        /// </summary>
        private void InicializarCanales()
        {
            galeriaCanales = new ListaDobleEnlazadaCircularCanales();

            // Agregar canales de ejemplo
            galeriaCanales.AgregarCanal("Big Buck Bunny (Demo)",
                "http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/BigBuckBunny.mp4");

            galeriaCanales.AgregarCanal("Tears of Steel (Demo)",
                "http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/TearsOfSteel.mp4");

            galeriaCanales.AgregarCanal("Canal 4 (Elefantes)",
                "http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ElephantsDream.mp4");

            galeriaCanales.AgregarCanal("Canal 5 (Sintel)",
                "http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/Sintel.mp4");

            galeriaCanales.AgregarCanal("Canal 6 (Lluvia)",
                "http://techslides.com/demos/sample-videos/small.mp4");

            galeriaCanales.AgregarCanal("Canal 7 (For Bigger Blazes)",
                "http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ForBiggerBlazes.mp4");

            galeriaCanales.AgregarCanal("Canal 8 (For Bigger Escape)",
                "http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ForBiggerEscapes.mp4");

            galeriaCanales.AgregarCanal("Canal 9 (For Bigger Fun)",
                "http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ForBiggerFun.mp4");

            galeriaCanales.AgregarCanal("Canal 10 (For Bigger Joyrides)",
                "http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ForBiggerJoyrides.mp4");

            galeriaCanales.AgregarCanal("Canal 11 (For Bigger Meltdowns)",
                "http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ForBiggerMeltdowns.mp4");

            galeriaCanales.AgregarCanal("Video de Tren (Líneas de Tren)",
                "https://www.pexels.com/download/video/3273637/");

            galeriaCanales.AgregarCanal("Canal 12 (Tráfico Ciudad)",
                "https://download.samplelib.com/mp4/sample-5s.mp4");

            galeriaCanales.AgregarCanal("Canal 13 (Autobús en Parque)",
                "https://download.samplelib.com/mp4/sample-10s.mp4");

            galeriaCanales.AgregarCanal("Canal 14 (Carretera)",
                "https://download.samplelib.com/mp4/sample-20s.mp4");

            galeriaCanales.AgregarCanal("Canal de Telenoticias Teletica (Telenoticias Teletica)",
                "https://www.teletica.com/multimedia/costa-rica-teletica-teletica-en-vivo-teletica-com-en-vivo-canal-7-telenoticias-en-viv_1216546");

            galeriaCanales.AgregarCanal("Subaru Outback en asfalto y tierra (Subaru Outback en asfalto y tierra)",
                "http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/SubaruOutbackOnStreetAndDirt.mp4");

            galeriaCanales.AgregarCanal("¿Qué coche puedes comprar por mil dólares? (¿Qué coche puedes comprar por mil dólares?)",
                "http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/WhatCarCanYouGetForAGrand.mp4");

            // Reproducir el primer canal disponible
            ReproducirCanal(galeriaCanales.ObtenerCanalActual());
        }

        /// <summary>
        /// Reproduce el canal recibido actualizando la interfaz y el reproductor.
        /// </summary>
        /// <param name="canal">Nodo del canal a reproducir.</param>
        private void ReproducirCanal(NodoCanal canal)
        {
            if (canal == null) return;

            lblNombreCanal.Text = $"📺 Canal: {canal.Nombre}";

            // Solo usamos Windows Media Player
            axWindowsMediaPlayer1.Visible = true;
            axWindowsMediaPlayer1.URL = canal.UrlStream;
        }

        /// <summary>
        /// Avanza al siguiente canal al hacer clic en el botón "Siguiente".
        /// </summary>
        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            ReproducirCanal(galeriaCanales.ObtenerSiguienteCanal());
        }

        /// <summary>
        /// Reinicia la lista al primer canal y lo reproduce.
        /// </summary>
        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            galeriaCanales.Reiniciar();
            ReproducirCanal(galeriaCanales.ObtenerCanalActual());
        }

        /// <summary>
        /// Evento ejecutado al cargar el formulario por primera vez.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Formulario cargado correctamente");
        }

        /// <summary>
        /// Retrocede al canal anterior al hacer clic en el botón "Anterior".
        /// </summary>
        private void btnAnterior_Click_1(object sender, EventArgs e)
        {
            ReproducirCanal(galeriaCanales.ObtenerAnteriorCanal());
        }
    }
}
