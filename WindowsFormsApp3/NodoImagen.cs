using System.Drawing; // Importa el espacio de nombres necesario para trabajar con imágenes (Image).

/// <summary>
/// Carrera Universitaria: Ingeniería Informática
/// Curso: Estructura de Datos (INFO-105)
/// Profesor: Alexander Benjamin Curling
/// Proyecto II: Listas Enlanzadas
/// Estudiantes: José Pablo Muñoz Zúñiga, Michael Steven Mora Ceas y Eddy Josue Guadamuz Gonzalez
/// </summary>

namespace WindowsFormsApp3
{
    /// <summary>
    /// Representa un nodo en una lista doblemente enlazada de imágenes.
    /// Cada nodo contiene una imagen y referencias al nodo siguiente y anterior.
    /// </summary>
    internal class NodoImagen
    {
        /// <summary>
        /// Imagen almacenada en el nodo.
        /// </summary>
        public Image Imagen { get; set; }

        /// <summary>
        /// Referencia al siguiente nodo en la lista.
        /// </summary>
        public NodoImagen Siguiente { get; set; }

        /// <summary>
        /// Referencia al nodo anterior en la lista.
        /// </summary>
        public NodoImagen Anterior { get; set; }

        /// <summary>
        /// Constructor que crea un nodo a partir de la ruta de una imagen.
        /// </summary>
        /// <param name="ruta">Ruta del archivo de imagen que se cargará en el nodo.</param>
        public NodoImagen(string ruta)
        {
            // Carga la imagen desde la ruta proporcionada.
            Imagen = Image.FromFile(ruta);

            // Inicialmente no hay nodos adyacentes.
            Siguiente = null;
            Anterior = null;
        }
    }
}
