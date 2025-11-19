using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp3; // Importa las clases ListaDobleEnlazada y NodoImagen

/// <summary>
/// Carrera Universitaria: Ingeniería Informática
/// Curso: Estructura de Datos (INFO-105)
/// Profesor: Alexander Benjamin Curling
/// Proyecto II: Listas Enlazadas
/// Estudiantes: José Pablo Muñoz Zúñiga, Michael Steven Mora Ceas y Eddy Josue Guadamuz Gonzalez
/// </summary>

namespace ListaEnlazadaImagenes
{
    /// <summary>
    /// Formulario principal que muestra una galería de imágenes usando una lista doblemente enlazada.
    /// Permite avanzar, retroceder y reiniciar la galería.
    /// </summary>
    public partial class FormPrincipal : Form
    {
        /// <summary>
        /// Lista doblemente enlazada que contiene todas las imágenes de la galería.
        /// </summary>
        private ListaDoblementeEnlazadaImagenes galeriaImagenes;

        /// <summary>
        /// Ruta base donde se encuentran las imágenes de la galería.
        /// Ajusta esta ruta según la ubicación real en tu equipo o usa rutas relativas si prefieres.
        /// </summary>
        private string basePath = @"C:\Users\josep\source\repos\Proyecto_2_de_Estructura_de_Datos_Finalizado\WindowsFormsApp3\Imagenes\";

        /// <summary>
        /// Constructor del formulario.
        /// Inicializa los componentes del formulario y la galería de imágenes.
        /// </summary>
        public FormPrincipal()
        {
            InitializeComponent(); // Inicializa los controles del formulario (generados por Designer).
            InicializarGaleria(); // Carga las imágenes en la lista doblemente enlazada.
        }

        /// <summary>
        /// Inicializa la galería agregando imágenes a la lista doblemente enlazada.
        /// </summary>
        private void InicializarGaleria()
        {
            galeriaImagenes = new ListaDoblementeEnlazadaImagenes();

            // Se agregan imágenes usando la ruta base.
            galeriaImagenes.AgregarImagen(basePath + "android.png");
            galeriaImagenes.AgregarImagen(basePath + "androidchocolate.png");
            galeriaImagenes.AgregarImagen(basePath + "androidcupcake.png");
            galeriaImagenes.AgregarImagen(basePath + "AVO1.png");
            galeriaImagenes.AgregarImagen(basePath + "android-logo-png_seeklogo-387092.png");
            galeriaImagenes.AgregarImagen(basePath + "android_social_media_logo_brand_icon-icons.com_61739.png");
            galeriaImagenes.AgregarImagen(basePath + "65-659910_apple-macbook-imac.png");
            galeriaImagenes.AgregarImagen(basePath + "mac-compare__ct98832ueaky_og.png");
            galeriaImagenes.AgregarImagen(basePath + "cropped-actualizar-kernel-linux-ubuntu.png");
            galeriaImagenes.AgregarImagen(basePath + "Linux-Transparent.png");

            // Si prefieres, puedes usar rutas absolutas individuales:
            // galeriaImagenes.AgregarImagen(@"C:\ruta\completa\imagen.png");

            // Muestra la primera imagen en el PictureBox.
            ActualizarPictureBox(galeriaImagenes.ObtenerImagenActual());
        }

        /// <summary>
        /// Actualiza el PictureBox con la imagen proporcionada.
        /// </summary>
        /// <param name="img">Imagen a mostrar en el PictureBox.</param>
        private void ActualizarPictureBox(Image img)
        {
            if (img != null)
            {
                pictureBoxImagen.Image = img;
            }
        }

        /// <summary>
        /// Evento del botón "Siguiente".
        /// Muestra la siguiente imagen en la galería.
        /// </summary>
        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            ActualizarPictureBox(galeriaImagenes.ObtenerSiguienteImagen());
        }

        /// <summary>
        /// Evento del botón "Reiniciar".
        /// Reinicia la galería al primer nodo y muestra la primera imagen.
        /// </summary>
        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            galeriaImagenes.Reiniciar();
            ActualizarPictureBox(galeriaImagenes.ObtenerImagenActual());
        }

        /// <summary>
        /// Evento que se ejecuta al cargar el formulario.
        /// Aquí se puede colocar código adicional de inicialización si es necesario.
        /// </summary>
        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            // Código opcional al iniciar el formulario
        }

        /// <summary>
        /// Evento del botón "Anterior".
        /// Muestra la imagen anterior en la galería.
        /// </summary>
        private void btnAnterior_Click_1(object sender, EventArgs e)
        {
            ActualizarPictureBox(galeriaImagenes.ObtenerAnteriorImagen());
        }
    }
}
