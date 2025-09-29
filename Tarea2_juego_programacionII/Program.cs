using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea2_juego_programacionII
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            bool continuar = true;
            int puntos = 0;

            while (continuar)
            {
                float numero1 = random.Next(100);
                float numero2 = random.Next(100);

                try
                {
                    Console.WriteLine("Bienvenido al juego de operaciones matematicas, digite cual de las operaciones deseas practicar: \n 1: Suma\" \n 2: Resta \n 3: Multiplicacion \n 4: Division");
                    byte operacion_selec = byte.Parse(Console.ReadLine());


                    switch (operacion_selec)
                    {
                        case 1:
                            Console.WriteLine($"Cual es el resultado de {numero1} + {numero2}?");
                            float resul_suma = (numero1 + numero2);

                            Console.WriteLine("Ingrese su respuesta de la operacion anterior: ");
                            float resultado1 = float.Parse(Console.ReadLine());

                            if (resul_suma == resultado1)
                            {
                                Console.WriteLine("Respuesta correcta");
                                puntos++;
                            }
                            else
                            {
                                Console.WriteLine($"Respuesta incorrecta, la respuesta correcta era {resul_suma}");
                            }
                            break;

                        case 2:
                            Console.WriteLine($"Cual es el resultado de {numero1} - {numero2}?");
                            float resul_resta = (numero1 - numero2);

                            Console.WriteLine("Ingrese su respuesta de la operacion anterior: ");
                            float resultado2 = float.Parse(Console.ReadLine());

                            if (resul_resta == resultado2)
                            {
                                Console.WriteLine("Respuesta correcta");
                                puntos++;
                            }
                            else
                            {
                                Console.WriteLine($"Respuesta incorrecta, la respuesta correcta era {resul_resta}");
                            }
                            break;

                        case 3:
                            Console.WriteLine($"Cual es el resultado de {numero1} * {numero2}?");
                            float resul_multiplicacion = (numero1 * numero2);

                            Console.WriteLine("Ingrese su respuesta de la operacion anterior: ");
                            float resultado3 = float.Parse(Console.ReadLine());

                            if (resul_multiplicacion == resultado3)
                            {
                                Console.WriteLine("Respuesta correcta");
                                puntos++;
                            }
                            else
                            {
                                Console.WriteLine($"Respuesta incorrecta, la respuesta correcta era {resul_multiplicacion}");
                            }
                            break;

                        case 4:

                            Console.WriteLine($"Cual es el resultado de {numero1} / {numero2}?");
                            float resul_division = (numero1 / numero2);

                            Console.WriteLine("Ingrese su respuesta de la operacion anterior:");
                            float resultado4 = float.Parse(Console.ReadLine());


                            if (resul_division == resultado4)
                            {
                                Console.WriteLine("Respuesta correcta");
                                puntos++;
                            }
                            else
                            {
                                Console.WriteLine($"Respuesta incorrecta, la respuesta correcta era {(resul_division)}");
                            }
                            break;

                        default:
                            Console.WriteLine("Opcion no válida, seleccione una opción del 1 al 4.");
                            break;
                    }
                }
                catch (FormatException ex) 
                {
                    Console.WriteLine("Digite un numero y no un texto");
                }

                Console.WriteLine("\n Desea continuar jugando? (si/no)");
                string respuesta = Console.ReadLine().ToLower();

                if (respuesta == "no")
                {
                    continuar = false;
                    Console.WriteLine($"Gracias por haber jugado, ganaste {puntos} puntos");
                }

                
            }
        }
    }
}