using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace file_explorer
{
    class Program
    {
        static void Main(string[] args)
        {
            // Variable que almacenará la ruta a explorar
            string directorio;

            do
            {
                // Pide al usuario que ingrese la ruta que vamos a explorar
                Console.Write("Ingrese la ruta del directorio:");
                directorio = Console.ReadLine();

                // Verifica si la ruta existe
                if (!Directory.Exists(directorio))
                {
                    Console.WriteLine("Ruta desconocida. Por favor ingrese una ruta valida");
                }
            } while (!Directory.Exists(directorio)); // Mientras el directorio no exista, seguiremos pidiendo uno valido

            // Si el directorio ingresado si existe, salimos del do-while y ejecutamos el metodo con ese directorio como argumento
            ExplorarDirectorio(directorio);
        }

        static void ExplorarDirectorio(string directorioPa)
        {
            // Variable para controlar el ciclo encargado de seguir ejecutando el programa
            bool continuar = true;

            // Mientras la variable "continuar" sea verdadera, el programa seguirá ejecutándose
            while (continuar)
            {
                Console.Clear();
                // Mostramos con un mensaje el nombre del directorio que se está explorando
                Console.WriteLine($"Contenido de: {directorioPa}\n");

                // Obtenemos una lista de todos los archivos y subdirectorios
                string[] archivosSubdirectorios = Directory.GetFileSystemEntries(directorioPa);

                // Mostramos el contenido del directorio en una tabla
                MostrarTabla(archivosSubdirectorios);

                // Le pedimos al usuario que ingrese una opción de las mostradas en la tabla, según su indice.
                // O igual le damos la opción de sali "s" del programa, o de navegar hacia atras en la ruta "a"
                Console.Write("Ingresa el numero de la opcion que deseas explorar (o 'a' para ir hacia atrás en la ruta, 'n' para ingresar una nueva ruta, o 's' para salir): ");
                string opcion = Console.ReadLine();

                // Analizamos las opciones usando una estructura else-if

                // Logica para salir del programa
                if (opcion.ToLower() == "s") // Convertimos la minuscula la "s"
                {
                    // Asignamos el valor de "false" a la variable continuar, lo que hace que el programa termine  
                    continuar = false;
                }
                else if (opcion.ToLower() == "a") // Logica para regresar a la ruta
                {
                    // Para regresar un nivel en la ruta, usamos a GetDirectoryname para extraer la ultima parte de la ruta, de esta forma logramos volver hacia atras
                    directorioPa = Path.GetDirectoryName(directorioPa);
                }
                else if (opcion.ToLower() == "n") // Logica para explorar una nueva ruta
                {
                    Console.Clear();

                    // Pedimos al usuario que vuelva a ingresar una ruta para poder explorarla
                    Console.Write("Ingresa la nueva ruta: ");
                    string nuevaRuta = Console.ReadLine();

                    // Verificamos si es una ruta valida
                    if (Directory.Exists(nuevaRuta))
                    {
                        directorioPa = nuevaRuta;
                    }
                    else
                    {
                        // Le hacemos saber al usuario que la ruta ingresada no es valida
                        Console.WriteLine("Ingresa una ruta valida");
                        // Dejamos que el usuario vea que se equivoco, y no escogio un directorio
                        Console.WriteLine("Presiona cualquier tecla para continuar...");
                        Console.ReadKey();
                    }
                }
                else if (Convert.ToInt32(opcion) >= 0 && Convert.ToInt32(opcion) < archivosSubdirectorios.Length) // Verificamos que la opcion numerica (indice) sea valida, que se encuentre dentro del rango existente
                {
                    // Si es valida entonces convertimos la opcion a un valor entero que podamos manipular
                    int opcionEscogida = Convert.ToInt32(opcion);

                    // verificamos si la opcion es un directorio valido
                    if (Directory.Exists(archivosSubdirectorios[opcionEscogida]))
                    {
                        // Si lo es, entonces le asignamos esa ruta a la variable "directorioPa" para navegar dentro de el
                        directorioPa = archivosSubdirectorios[opcionEscogida];
                    }
                    else
                    {
                        // Si la opcion no es un directorio, entonces es un archivo, asi que llamamos al metodo que nos permite trabajar con ellos
                        OperacionesArchivos(archivosSubdirectorios[opcionEscogida]);
                    }
                }
                else
                {
                    // Si no se ingresa una opcion valida, entonces tendremos que indicarselo al usuario
                    Console.WriteLine("¡Ingresa un numero valido o 'a' para regresar, 's' para salir! o 'n' para una nueva ruta");
                }
            }
        }

        // Metodo usado para mostrar a los archivos y subdirectorios de forma ordenada
        static void MostrarTabla(string[] archivosSubdirectoriosPa)
        {
            // Imprimimos los titulos de la tabla, dejando espacios y colocandolos a la izquierda
            Console.WriteLine($"{"indice",-8}{"Nombre",-50}{"Tipo",-13}");

            // Instanciamos a string para crear una cadena con guiones que separen a los titulos del contenido de la tabla, y lo hacemos del total del espacio de la suma de los titulos
            String guiones = new string('-', 71);

            // Imprimimos los guiones
            Console.WriteLine(guiones);

            // Declaramos variables para guardar el nombre del archivo/subdirectorio y su tipo
            string nombre, tipo;

            // Recorremos a la matriz que contiene a los archivos y subdirectorios
            for (int i = 0; i < archivosSubdirectoriosPa.Length; i++)
            {
                // Extraemos solo el nombre del archivo o subdirectorio de la posicion en que nos encontremos y se lo asignamos a una variable "nombre"
                nombre = Path.GetFileName(archivosSubdirectoriosPa[i]);

                // Si existe un subdirectorio en nuestra posicion actual (for)
                if (Directory.Exists(archivosSubdirectoriosPa[i]))
                {
                    // Entonces el tipo será "Subdirectorio"
                    tipo = "Subdirectorio";
                }
                else
                {
                    // si no, entonces extraemos la extensión del archivo en el que estemos y se lo asignamos a "tipo"
                    tipo = Path.GetExtension(archivosSubdirectoriosPa[i]);
                }

                // Mostramos un indice para el elemento en el que estemos, su nombre (sin ruta completa) y su tipo
                // Usamos la interpolación de cadenas para alinear los elemento "i", "nombre" y "tipo" 
                Console.WriteLine($"{i,-8}{nombre,-50}{tipo,-13}");
            }
            // Dejamos un espacio despues de mostrar la tabla
            Console.WriteLine();
        }

        // Método para realizar operaciones con archivos tales como copiar, mover, eliminar y renombrar de un archivo
        static void OperacionesArchivos(string rutaArchivoPa)
        {
            // Variables para colocar rutas y respuestas de las 4 operaciones
            string rutaCopiarArchivo, rutaMoverArchivo, destinoArchivo, respuestaRemplazo, respuestaEliminar, respuestaRenombrar, nuevoNombreArchivo, rutaArchivoRenombrado;

            // Extraemos el nombre del archivo y su extensión para mostrarlo
            string nombreArchivo = Path.GetFileName(rutaArchivoPa);

            // Mostramos el nombre del archivo
            Console.WriteLine($"\n\n¿Qué deseas hacer con el archivo [{nombreArchivo}]?");

            // Mostramos las opciones de operaciones
            Console.WriteLine("1. Copiar");
            Console.WriteLine("2. Mover");
            Console.WriteLine("3. Eliminar");
            Console.WriteLine("4. Renombrar");

            Console.Write("Ingresa el numero de la operacion que deseas realizar: ");
            int opcionArchivo = Convert.ToInt32(Console.ReadLine());

            switch (opcionArchivo)
            {
                case 1:
                    // Preguntamos la ruta donde se quiere copiar el archivo
                    Console.Write("\nIngresa la ruta donde deseas copiar el archivo: ");
                    rutaCopiarArchivo = Console.ReadLine();

                    // Verificamos si la ruta existe
                    if (Directory.Exists(rutaCopiarArchivo))
                    {
                        // Creamos la ruta de destino con el nombre del archivo ya incluido
                        destinoArchivo = Path.Combine(rutaCopiarArchivo, nombreArchivo);

                        // Verificamos que el archivo no exista en el destino
                        if (!File.Exists(destinoArchivo))
                        {
                            // Copiamos el archivo
                            File.Copy(rutaArchivoPa, destinoArchivo);

                            // Le hacemos saber al usuario que la operación se realizó correctamente
                            MensajeRealizadoConExito("copiado");

                        }
                        else
                        {
                            Console.Write($"\nEl archivo [{nombreArchivo}] ya existe en la ruta de destino. ¿Deseas reemplazarlo? (s/n): ");
                            respuestaRemplazo = Console.ReadLine();

                            if (respuestaRemplazo.ToLower() == "s")
                            {
                                // Copiamos el archivo
                                File.Copy(rutaArchivoPa, destinoArchivo, true);

                                // Le hacemos saber al usuario que la operación se realizó correctamente
                                MensajeRealizadoConExito("copiado");

                            }
                            else
                            {
                                // Le hacemos saber al usuario que la operación fue cancelada
                                MensajeOperacionCancelada();
                            }
                        }
                    }
                    else
                    {
                        // Metodo que muestra un mensaje cuando la ruta ingresada no es valida
                        MensajeRutaNoValida();

                    }
                    break;
                case 2:
                    // Preguntamos la ruta donde se quiere mover el archivo
                    Console.Write("\nIngresa la ruta donde deseas mover el archivo: ");
                    rutaMoverArchivo = Console.ReadLine();

                    // Verificamos que la ruta ingresada exista
                    if (Directory.Exists(rutaMoverArchivo))
                    {
                        // Creamos la ruta de destino con el nombre del archivo ya incluido
                        destinoArchivo = Path.Combine(rutaMoverArchivo, nombreArchivo);

                        // Verificamos que el archivo no exista en el destino
                        if (!File.Exists(destinoArchivo))
                        {
                            // Movemos el archivo
                            File.Move(rutaArchivoPa, destinoArchivo);

                            // Le hacemos saber al usuario que la operación se realizó correctamente
                            MensajeRealizadoConExito("movido");
                        }
                        else
                        {
                            Console.Write($"\nEl archivo [{nombreArchivo}] ya existe en la ruta de destino. ¿Deseas reemplazarlo? (s/n): ");
                            respuestaRemplazo = Console.ReadLine();

                            if (respuestaRemplazo.ToLower() == "s")
                            {
                                // Primero eliminamos el archivo, Porque .NET Framework no permite sobreescribir cuando movemos un archivo
                                File.Delete(rutaArchivoPa);

                                // Ahora si movemos el archivo
                                File.Move(rutaArchivoPa, destinoArchivo);

                                // Le hacemos saber al usuario que la operación se realizó correctamente
                                MensajeRealizadoConExito("movido");
                            }
                            else
                            {
                                // Le hacemos saber al usuario que la operación fue cancelada
                                MensajeOperacionCancelada();
                            }
                        }
                    }
                    else
                    {
                        // Metodo que muestra un mensaje cuando la ruta ingresada no es valida
                        MensajeRutaNoValida();
                    }
                    break;
                case 3:
                    // Preguntamos si el usuario desea eliminar el archivo
                    Console.Write($"\n¿Estás seguro de que deseas eliminar el archivo [{nombreArchivo}]? (s/n): ");
                    respuestaEliminar = Console.ReadLine();

                    if (respuestaEliminar.ToLower() == "s")
                    {
                        // Eliminamos el archivo
                        File.Delete(rutaArchivoPa);

                        // Le hacemos saber al usuario que la operación se realizó correctamente
                        MensajeRealizadoConExito("eliminado");
                    }
                    else
                    {
                        // Le hacemos saber al usuario que la operación fue cancelada
                        MensajeOperacionCancelada();
                    }
                    break;
                case 4:
                    // Pedimos al usuario que ingrese el nuevo nombre del archivo
                    Console.Write("\nIngresa el nuevo nombre para el archivo (con extensión): ");
                    nuevoNombreArchivo = Console.ReadLine();

                    // Confirmamos que sea correcto
                    Console.Write($"\n¿Estás seguro de que deseas renombrar el archivo [{nombreArchivo}] a [{nuevoNombreArchivo}]? (s/n): ");
                    respuestaRenombrar = Console.ReadLine();

                    if (respuestaRenombrar.ToLower() == "s")
                    {
                        // En caso de querer renombrar, creamos la nueva ruta del archivo con el nuevo nombre, para ello quitamos el nombre de la ruta original y le concatenamos el nuevo
                        rutaArchivoRenombrado = Path.Combine(Path.GetDirectoryName(rutaArchivoPa), nuevoNombreArchivo);

                        // Movemos el archivo, esto para simular el renombre
                        File.Move(rutaArchivoPa, rutaArchivoRenombrado);

                        // Le hacemos saber al usuario que la operación se realizó correctamente
                        MensajeRealizadoConExito("renombrado");

                    }
                    else if (respuestaRenombrar.ToLower() == "n")
                    {
                        // Le hacemos saber al usuario que la operación fue cancelada
                        MensajeOperacionCancelada();
                    }
                    break;
                default:
                    Console.WriteLine("¡Escoge una opción válida!");
                    Console.Write("Presiona cualquier tecla para continuar...");
                    Console.ReadKey();
                    break;
            }
        }

        // Metodo que muestra un mensaje cuando la ruta ingresada no es valida
        static void MensajeRutaNoValida()
        {
            // Le hacemos saber al usuario que ha ingresado una ruta no valida
            Console.WriteLine("\n¡Ingresa una ruta valida!");
            // Dejamos que el usuario vea que se equivoco, y no escogio un directorio
            Console.WriteLine("Presiona cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // Metodo que  muestra cuando una operacion fue cancelada
        static void MensajeOperacionCancelada()
        {
            // Cancelamos la operación
            Console.WriteLine($"\n¡Operación cancelada por el usuario!");
            Console.WriteLine("Presiona cualquier tecla para continuar...");
            Console.ReadKey();
        }

        static void MensajeRealizadoConExito(string tipoMovimientoPa)
        {
            // Le hacemos saber al usuario que la operación se realizó correctamente
            Console.WriteLine($"\n¡El archivo se ha {tipoMovimientoPa} con éxito!");
            Console.WriteLine("Presiona cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}