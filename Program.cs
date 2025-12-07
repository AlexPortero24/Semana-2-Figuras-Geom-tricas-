using System; 
// Importa las funcionalidades básicas de C#, como leer y mostrar datos en consola.

class figurasgeometricas
// Se declara una clase llamada 'figurasgeometricas' que contendrá el método principal.
{
    static void Main(string[] args)
    // Método principal del programa. La ejecución del código inicia aquí.
    {
        int opcion;
        // Se declara una variable entera llamada 'opcion' que almacenará las elecciones del usuario.

        do
        // Inicio de un ciclo 'do-while' que repetirá el menú mientras el usuario no elija salir.
        {
            Console.WriteLine("===================================");
            // Muestra una línea decorativa en pantalla.

            Console.WriteLine("   CALCULADORA DE FIGURAS GEOMETRICAS");
            // Título principal que indica el propósito del programa.

            Console.WriteLine("===================================");
            // Otra línea decorativa.

            Console.WriteLine("1) Calcular área y perímetro del cuadrado");
            // Opción 1 del menú.

            Console.WriteLine("2) Calcular área y perímetro del triángulo");
            // Opción 2 del menú.

            Console.WriteLine("0) Salir");
            // Opción para cerrar el programa.

            Console.Write("Ingrese una opción: ");
            // Mensaje para pedir al usuario que elija una opción.

            opcion = int.Parse(Console.ReadLine());
            // Lee el dato ingresado como texto y lo convierte a número entero.

            Console.WriteLine();
            // Línea en blanco para que el resultado se vea más ordenado.

            switch (opcion)
            // Estructura que ejecuta un bloque de código según el valor de 'opcion'.
            {
                case 1:
                    // Si el usuario eligió la opción 1:
                    Console.Write("Ingrese el valor del lado del cuadrado: ");
                    // Pide la medida del lado.

                    double lado = double.Parse(Console.ReadLine());
                    // Lee el valor escrito, lo convierte a decimal y lo guarda en 'lado'.

                    cuadrado c = new cuadrado(lado);
                    // Se crea un objeto 'c' de tipo cuadrado, enviando el lado al constructor.

                    Console.WriteLine("Área del cuadrado: " + c.area());
                    // Muestra el resultado del método area() del objeto.

                    Console.WriteLine("Perímetro del cuadrado: " + c.perimetro());
                    // Muestra el resultado del método perimetro() del objeto.

                    Console.WriteLine();
                    // Línea vacía para separar visualmente los resultados.
                    break;
                    // Termina el bloque del caso 1.

                case 2:
                    // Si el usuario eligió la opción 2:
                    Console.Write("Ingrese la base del triángulo: ");
                    // Pide la base.

                    double baseT = double.Parse(Console.ReadLine());
                    // Convierte lo ingresado y lo guarda en 'baseT'.

                    Console.Write("Ingrese la altura del triángulo: ");
                    // Pide la altura.

                    double altura = double.Parse(Console.ReadLine());
                    // Convierte lo ingresado y lo guarda en 'altura'.

                    triangulo t = new triangulo(baseT, altura);
                    // Crea un objeto de tipo triangulo enviando base y altura.

                    Console.WriteLine("Área del triángulo: " + t.area());
                    // Muestra el área calculada por el objeto.

                    Console.WriteLine("Perímetro del triángulo: " + t.perimetro());
                    // Muestra el perímetro calculado.

                    Console.WriteLine();
                    // Línea en blanco visual.
                    break;
                    // Fin del bloque del caso 2.

                case 0:
                    // Si el usuario elige 0:
                    Console.WriteLine("Saliendo del programa...");
                    // Mensaje de salida.
                    break;
                    // Termina este bloque.

                default:
                    // Si el usuario escribe un número diferente a 0,1 o 2:
                    Console.WriteLine("Opción incorrecta.");
                    // Se informa que la opción no es válida.
                    break;
                    // Termina este bloque.
            }

        } while (opcion != 0);
        // El menú se repetirá mientras 'opcion' no sea 0.
    }
}

