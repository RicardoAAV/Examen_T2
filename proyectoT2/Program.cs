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

        double pro = 0;
        double alto = 0;
        double bajo = 0;

        CalcularEstadisticas(notas, ref pro, ref alto, ref bajo);

        int ap = 0;
        for (int i = 0; i < notas.Length; i++)
        {
            ap = ap + VerificarAprobado(notas[i]);
        }

        int des = cantidad - ap;

        
        double porcAprobados = ((double)ap / cantidad) * 100;
        double porcDesaprobados = ((double)des / cantidad) * 100;

        string textoNotas = "[";
        for (int i = 0; i < notas.Length; i++)
        {
            textoNotas = textoNotas + notas[i];
            if (i < notas.Length - 1)
            {
                textoNotas = textoNotas + ", "; 
            }
        }
        textoNotas = textoNotas + "]";

        Console.WriteLine("--- Reporte del Salón ---");
        Console.WriteLine("Notas ingresadas: " + textoNotas);
        Console.WriteLine("Promedio        : " + Math.Round(pro, 2));
        Console.WriteLine("Nota máxima     : " + alto);
        Console.WriteLine("Nota mínima     : " + bajo);
        Console.WriteLine(); 
        Console.WriteLine("Aprobados       : " + ap + " (" + Math.Round(porcAprobados, 2) + "%)");
        Console.WriteLine("Desaprobados     : " + des + " (" + Math.Round(porcDesaprobados, 2) + "%)");

        if (porcDesaprobados > 75.0)
        {
            Console.WriteLine("\n¡ALERTA!: Se ha desaprobado más del 75% del salón.");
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

            if (arregloNotas[i] > max) max = arregloNotas[i];
            if (arregloNotas[i] < min) min = arregloNotas[i];
        }
        promedio = sumaTotal / arregloNotas.Length;
    }

    static int VerificarAprobado(double unaNota)
    {
        if (unaNota >= 12) return 1;
        else return 0;
    }
}
