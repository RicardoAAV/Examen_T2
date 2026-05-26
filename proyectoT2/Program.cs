using System;

class Program
{
    static void Main()
    {
        Console.Write("¿Cuántas notas deseas ingresar? ");
        int cantidad = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine(); 

        double[] notas = new double[cantidad];

        for (int i = 0; i < cantidad; i++)
        {
            while (true)
            {
                Console.Write("Ingresa la nota " + (i + 1) + ": ");
                double notaIngresada = Convert.ToDouble(Console.ReadLine());

                if (notaIngresada >= 0 && notaIngresada <= 20)
                {
                    notas[i] = notaIngresada;
                    Console.WriteLine(); 
                    break; 
                }
                else
                {
                    Console.WriteLine("Nota inválida, ingresa entre 0 y 20.\n");
                }
            }
        }
    }
}
