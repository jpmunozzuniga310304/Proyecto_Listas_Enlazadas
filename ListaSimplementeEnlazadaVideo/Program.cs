using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
    /// Clase principal que contiene el punto de entrada de la aplicación.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Método principal (entry point) donde inicia la ejecución del programa.
        /// Configura los estilos visuales y el renderizado de texto,
        /// luego inicia la ejecución del formulario principal de la aplicación.
        /// </summary>
        [STAThread] // Indica que el modelo de subprocesamiento es Single Thread Apartment (requerido por Windows Forms).
        static void Main()
        {
            // Habilita estilos visuales modernos para la aplicación Windows Forms.
            Application.EnableVisualStyles();

            // Configura el renderizado de texto para ser compatible con versiones anteriores.
            Application.SetCompatibleTextRenderingDefault(false);

            // Inicia la ejecución del formulario principal de la aplicación.
            Application.Run(new Form1());
        }
    }
}
