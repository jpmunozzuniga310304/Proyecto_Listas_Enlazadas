using System;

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
    /// Lista doblemente enlazada circular para reproducir canales de video.
    /// Permite avanzar, retroceder y reiniciar el puntero actual.
    /// </summary>
    internal class ListaDobleEnlazadaCircularCanales
    {
        private NodoCanal Cabeza { get; set; }
        private NodoCanal actual;

        public ListaDobleEnlazadaCircularCanales()
        {
            Cabeza = null;
            actual = null;
        }

        /// <summary>
        /// Agrega un nuevo canal a la lista.
        /// </summary>
        public void AgregarCanal(string nombre, string url)
        {
            NodoCanal nuevoNodo = new NodoCanal(nombre, url);

            if (Cabeza == null)
            {
                Cabeza = nuevoNodo;
                Cabeza.Siguiente = Cabeza; // Apunta a sí mismo para circularidad
                Cabeza.Anterior = Cabeza;
                actual = Cabeza;
                return;
            }

            // Insertar al final de la lista circular
            NodoCanal ultimo = Cabeza.Anterior;

            ultimo.Siguiente = nuevoNodo;
            nuevoNodo.Anterior = ultimo;

            nuevoNodo.Siguiente = Cabeza;
            Cabeza.Anterior = nuevoNodo;
        }

        /// <summary>
        /// Devuelve el canal actual.
        /// </summary>
        public NodoCanal ObtenerCanalActual()
        {
            return actual;
        }

        /// <summary>
        /// Avanza al siguiente canal y lo devuelve.
        /// </summary>
        public NodoCanal ObtenerSiguienteCanal()
        {
            if (actual != null)
            {
                actual = actual.Siguiente;
            }
            return actual;
        }

        /// <summary>
        /// Retrocede al canal anterior y lo devuelve.
        /// </summary>
        public NodoCanal ObtenerAnteriorCanal()
        {
            if (actual != null)
            {
                actual = actual.Anterior;
            }
            return actual;
        }

        /// <summary>
        /// Reinicia el puntero al primer canal.
        /// </summary>
        public void Reiniciar()
        {
            actual = Cabeza;
        }
    }
}
