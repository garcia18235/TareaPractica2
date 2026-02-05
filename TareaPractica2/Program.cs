using System;
using System.Collections.Generic;

namespace TareaPractica2
{
   
    public delegate T OperacionMatematica<T>(T a, T b);

 
    public class ListaNumerica<T>
    {
        private List<T> numeros = new List<T>();

     
        public void AgregarNumero(T numero)
        {
            numeros.Add(numero);
        }

        public T EjecutarOperacion(OperacionMatematica<T> operacion)
        {
            if (numeros.Count < 2)
            {
                throw new InvalidOperationException("La lista debe contener al menos dos números.");
            }

            T resultado = numeros[0];

            for (int i = 1; i < numeros.Count; i++)
            {
                resultado = operacion(resultado, numeros[i]);
            }

            return resultado;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Seleccione el tipo de dato:");
            Console.WriteLine("1. int");
            Console.WriteLine("2. double");
            Console.WriteLine("3. decimal");

            string opcionTipo = Console.ReadLine()!;

            switch (opcionTipo)
            {
                case "1":
                    EjecutarPrograma<int>(int.Parse);
                    break;
                case "2":
                    EjecutarPrograma<double>(double.Parse);
                    break;
                case "3":
                    EjecutarPrograma<decimal>(decimal.Parse);
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }

        static void EjecutarPrograma<T>(Func<string, T> parser)
        {
            ListaNumerica<T> lista = new ListaNumerica<T>();
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("\nMenú:");
                Console.WriteLine("1. Agregar número");
                Console.WriteLine("2. Sumar");
                Console.WriteLine("3. Restar");
                Console.WriteLine("4. Multiplicar");
                Console.WriteLine("5. Dividir");
                Console.WriteLine("6. Salir");

                string opcion = Console.ReadLine()!;

                try
                {
                    switch (opcion)
                    {
                        case "1":
                            Console.Write("Ingrese un número: ");
                            T numero = parser(Console.ReadLine()!);
                            lista.AgregarNumero(numero);
                            break;

                        case "2":
                            Console.WriteLine("Resultado: " +
                                lista.EjecutarOperacion((a, b) => (dynamic)a + (dynamic)b));
                            break;

                        case "3":
                            Console.WriteLine("Resultado: " +
                                lista.EjecutarOperacion((a, b) => (dynamic)a - (dynamic)b));
                            break;

                        case "4":
                            Console.WriteLine("Resultado: " +
                                lista.EjecutarOperacion((a, b) => (dynamic)a * (dynamic)b));
                            break;

                        case "5":
                            Console.WriteLine("Resultado: " +
                                lista.EjecutarOperacion((a, b) =>
                                {
                                    if ((dynamic)b == 0)
                                        throw new DivideByZeroException("No se puede dividir entre cero.");
                                    return (dynamic)a / (dynamic)b;
                                }));
                            break;

                        case "6":
                            salir = true;
                            break;

                        default:
                            Console.WriteLine("Opción no válida.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Formato de número incorrecto.");
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
    }
}
