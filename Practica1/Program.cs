using System;

int[,] GenerateMatrix(int n, int m)
{
    Random rnd = new Random();
    int[,] a = new int[n, m];

    for (int i = 0; i < n; i++)
        for (int j = 0; j < m; j++)
            a[i, j] = rnd.Next(-10, 10);

    return a;
}

void PrintMatrix(int[,] a)
{
    int n = a.GetLength(0);
    int m = a.GetLength(1);

    Console.WriteLine("Сгенерированная матрица:");
    for (int i = 0; i < n; i++)
    {
        for (int j = 0; j < m; j++)
            Console.Write($"{a[i, j],4}");
        Console.WriteLine();
    }
}

void PrintNegativeColumns(int[,] a)
{
    int n = a.GetLength(0);
    int m = a.GetLength(1);
    bool found = false;

    Console.Write("Столбцы только с отрицательными элементами: ");
    for (int j = 0; j < m; j++)
    {
        bool onlyNegatives = true;
        for (int i = 0; i < n; i++)
        {
            if (a[i, j] >= 0)
            {
                onlyNegatives = false;
                break;
            }
        }
        if (onlyNegatives)
        {
            Console.Write((j + 1) + " ");
            found = true;
        }
    }

    if (!found)
        Console.Write("таких столбцов нет");
    Console.WriteLine();
}

Console.Write("Введите n и m: ");
int n = int.Parse(Console.ReadLine());
int m = int.Parse(Console.ReadLine());

int[,] matrix = GenerateMatrix(n, m);
PrintMatrix(matrix);
PrintNegativeColumns(matrix);