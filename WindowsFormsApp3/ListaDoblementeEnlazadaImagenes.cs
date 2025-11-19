using System.Drawing; // Se importa el espacio de nombres para trabajar con imágenes (Image).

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
    /// Representa una lista doblemente enlazada de imágenes.
    /// Permite agregar imágenes, navegar hacia adelante y atrás, y obtener la imagen actual.
    /// </summary>
    internal class ListaDoblementeEnlazadaImagenes
    {
        // Propiedad que apunta al primer nodo (cabeza) de la lista.
        private NodoImagen Cabeza { get; set; }

        // Nodo que indica la posición actual en la lista.
        private NodoImagen actual;

        /// <summary>
        /// Constructor que inicializa la lista vacía.
        /// </summary>
        public ListaDoblementeEnlazadaImagenes()
        {
            Cabeza = null; // Inicialmente no hay nodos.
            actual = null; // El nodo actual tampoco apunta a nada.
        }

        /// <summary>
        /// Agrega una nueva imagen al final de la lista.
        /// </summary>
        /// <param name="ruta">Ruta de la imagen a agregar.</param>
        public void AgregarImagen(string ruta)
        {
            NodoImagen nuevoNodo = new NodoImagen(ruta); // Crea un nuevo nodo con la imagen.

            // Si la lista está vacía, el nuevo nodo será la cabeza y el nodo actual.
            if (Cabeza == null)
            {
                Cabeza = nuevoNodo;
                actual = Cabeza;
                return;
            }

            // Si la lista ya tiene nodos, se recorre hasta el último nodo.
            NodoImagen temp = Cabeza;
            while (temp.Siguiente != null)
            {
                temp = temp.Siguiente;
            }

            // Se agrega el nuevo nodo al final de la lista.
            temp.Siguiente = nuevoNodo;
            nuevoNodo.Anterior = temp; // Se enlaza hacia atrás para mantener la doble conexión.
        }

        /// <summary>
        /// Mueve el nodo actual al siguiente nodo y devuelve su imagen.
        /// </summary>
        /// <returns>Imagen del siguiente nodo o null si no existe.</returns>
        public Image ObtenerSiguienteImagen()
        {
            if (actual == null) return null; // No hay imágenes en la lista.

            // Solo se mueve si hay un nodo siguiente.
            if (actual.Siguiente != null)
                actual = actual.Siguiente;

            return actual.Imagen; // Devuelve la imagen del nodo actual.
        }

        /// <summary>
        /// Mueve el nodo actual al nodo anterior y devuelve su imagen.
        /// </summary>
        /// <returns>Imagen del nodo anterior o null si no existe.</returns>
        public Image ObtenerAnteriorImagen()
        {
            if (actual == null) return null; // No hay imágenes en la lista.

            // Solo se mueve si hay un nodo anterior.
            if (actual.Anterior != null)
                actual = actual.Anterior;

            return actual.Imagen; // Devuelve la imagen del nodo actual.
        }

        /// <summary>
        /// Obtiene la imagen del nodo actual sin mover el puntero.
        /// </summary>
        /// <returns>Imagen del nodo actual o null si no hay.</returns>
        public Image ObtenerImagenActual()
        {
            return actual?.Imagen; // Operador ?. evita null reference.
        }

        /// <summary>
        /// Reinicia el puntero actual al inicio de la lista.
        /// </summary>
        public void Reiniciar()
        {
            actual = Cabeza;
        }
    }
}
