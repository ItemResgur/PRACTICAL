using System;

class Program
{
    static void Main()
    {
        
        Console.Write("elem ");
        int arraySize = int.Parse(Console.ReadLine()); 

        double[] numbers = new double[arraySize];

        for (int i = 0; i < arraySize; i++)
        {
            Console.Write($"Enter element a{i + 1}: ");
            numbers[i] = double.Parse(Console.ReadLine());
        }

        int maxIndex = 0;
        int minIndex = 0;

        for (int i = 1; i < arraySize; i++)
        {
            if (numbers[i] > numbers[maxIndex]) { maxIndex = i; }
            if (numbers[i] < numbers[minIndex]) { minIndex = i; }
        }

        double temp = numbers[maxIndex];
        numbers[maxIndex] = numbers[minIndex];
        numbers[minIndex] = temp;

        Console.WriteLine("\nResult:");
        for (int i = 0; i < arraySize; i++)
        {
            Console.Write(numbers[i] + " ");
        }




        Console.WriteLine("\n\n--------- 2 ------------\n");




        Console.Write("n: ");
        int matrixSize = int.Parse(Console.ReadLine()); 

        int[,] matrix = new int[matrixSize, matrixSize];

        for (int i = 0; i < matrixSize; i++) 
        {
            for (int j = 0; j < matrixSize; j++) 
            {
                if (j <= i)
                {
                    matrix[i, j] = matrixSize - i + j;
                }
                else
                {
                    matrix[i, j] = 0;
                }
            }
        }

        Console.WriteLine("\nMatrix");
        for (int i = 0; i < matrixSize; i++)
        {
            for (int j = 0; j < matrixSize; j++)
            {
                Console.Write(matrix[i, j] + "\t");
            }
            Console.WriteLine();
        }

        Console.WriteLine("\n");
        Console.ReadKey();
    }
}