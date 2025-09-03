using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clase_semana_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //crear un algoridmo para solicitar el 
         //nombre , edad , y que lo muestre

            //Entrada (declarar variables)  

            int edad; // edad = 18
            string nombre;  // nomre= jonathan salazar vigo
            int anionacimiento;

            //Proceso (loguica)
            Console.WriteLine("ingrese sus nombres:"); //mostrar psint, imprimir mensaje

           nombre= Console.ReadLine();//leer la consola
            Console.WriteLine("ingrese su edad");
            edad = int.Parse(Console.ReadLine());
            anionacimiento = 2025 - edad;//2000 = 2025 -25
            //Salida(mostrar el resultado)
            Console.WriteLine("bienbenido!");

            Console.WriteLine(nombre + "con edad :" + edad + "años"); //concatencion (+)
            Console.WriteLine("tu naciste en el año:" + anionacimiento);
        }
    }
}
