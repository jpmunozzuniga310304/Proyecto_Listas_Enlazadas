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
    /// Representa un nodo dentro de una lista doblemente enlazada circular que almacena información de un canal.
    /// </summary>
    internal class NodoCanal
    {
        /// <summary>
        /// Nombre del canal almacenado en este nodo.
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// URL del stream o recurso multimedia asociado al canal.
        /// </summary>
        public string UrlStream { get; set; }

        /// <summary>
        /// Referencia al siguiente nodo en la lista.
        /// </summary>
        public NodoCanal Siguiente { get; set; }

        /// <summary>
        /// Referencia al nodo anterior en la lista.
        /// </summary>
        public NodoCanal Anterior { get; set; }

        /// <summary>
        /// Constructor que inicializa un nodo con el nombre y la URL del canal.
        /// Además, establece las referencias del nodo siguiente y anterior en null.
        /// </summary>
        /// <param name="nombre">Nombre del canal a almacenar.</param>
        /// <param name="url">URL del canal a almacenar.</param>
        public NodoCanal(string nombre, string url)
        {
            Nombre = nombre;
            UrlStream = url;
            Siguiente = null;
            Anterior = null;
        }
    }
}
