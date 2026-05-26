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
    static void CalcularEstadisticas(double[] arregloNotas, ref double promedio, ref double max, ref double min)
    {
        double sumaTotal = 0;
        max = -1; 
        min = 21; 

        for (int i = 0; i < arregloNotas.Length; i++)
        {
            sumaTotal = sumaTotal + arregloNotas[i];

            if (arregloNotas[i] > max)
            {
                max = arregloNotas[i];
            }
            if (arregloNotas[i] < min)
            {
                min = arregloNotas[i];
            }
        }
        promedio = sumaTotal / arregloNotas.Length;
    }

    // Función por valor (determina si aprobó o no)
    static int VerificarAprobado(double unaNota)
    {
        if (unaNota >= 12)
        {
            return 1;
        }
        else
        {
            return 0;
        }
    }

}
