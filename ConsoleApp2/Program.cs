using System;

class Program
{
    static void Main()
    {
        Random rand = new Random();

        int[,] array1 = new int[3, 5];
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                array1[i, j] = rand.Next(10, 21);
                Console.Write(array1[i, j] + "\t");
            }
            Console.WriteLine();
        }

        int sumRow2 = 0, sumRow3 = 0;
        for (int j = 0; j < 5; j++)
        {
            sumRow2 += array1[1, j];
            sumRow3 += array1[2, j];
        }
        Console.WriteLine($"Сумма 2-й строки: {sumRow2}");
        Console.WriteLine($"Сумма 3-й строки: {sumRow3}");

        Console.WriteLine();

        int[,] array2 = new int[4, 6];
        int maxSum = 0;
        int maxRowIndex = 0;

        for (int i = 0; i < array2.GetLength(0); i++)
        {
            int rowSum = 0;
            for (int j = 0; j < array2.GetLength(1); j++)
            {
                array2[i, j] = rand.Next(10, 101);
                Console.Write(array2[i, j] + "\t");
                rowSum += array2[i, j];
            }
            Console.WriteLine($"| Сумма строки {i}: {rowSum}");

            if (rowSum > maxSum)
            {
                maxSum = rowSum;
                maxRowIndex = i;
            }
        }
        Console.WriteLine($"Максимальная сумма: {maxSum}, строка: {maxRowIndex}");

        Console.WriteLine();

        int size = 5;
        int[,] squareMatrix = new int[size, size];
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                squareMatrix[i, j] = rand.Next(-50, 51);
                Console.Write(squareMatrix[i, j] + "\t");
            }
            Console.WriteLine();
        }

        Console.Write("Положительные элементы главной диагонали: ");
        for (int i = 0; i < size; i++)
        {
            if (squareMatrix[i, i] > 0)
                Console.Write(squareMatrix[i, i] + " ");
        }

        Console.Write("\nПоложительные элементы побочной диагонали: ");
        for (int i = 0; i < size; i++)
        {
            int j = size - 1 - i;
            if (squareMatrix[i, j] > 0)
                Console.Write(squareMatrix[i, j] + " ");
        }

        Console.WriteLine("\n\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}