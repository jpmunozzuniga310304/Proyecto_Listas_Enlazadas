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

namespace ListaEnlazadaImagenes
{
    /// <summary>
    /// Clase principal de la aplicación.
    /// Contiene el método Main, que es el punto de entrada de la aplicación Windows Forms.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// Configura la apariencia de la aplicación y arranca el formulario principal.
        /// </summary>
        [STAThread] // Indica que el modelo de subprocesos es de un solo hilo, necesario para Windows Forms.
        static void Main()
        {
            // Habilita estilos visuales modernos para la aplicación (temas de Windows).
            Application.EnableVisualStyles();

            // Configura el renderizado de texto compatible con versiones anteriores de Windows Forms.
            Application.SetCompatibleTextRenderingDefault(false);

            // Inicia la aplicación y abre el formulario principal.
            Application.Run(new FormPrincipal());
        }
    }
}
