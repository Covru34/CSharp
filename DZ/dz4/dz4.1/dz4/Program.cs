using System.Runtime.ExceptionServices;
using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

int[] A = new int[5];
double[,] B = new double[3, 4];

Console.WriteLine("Введіть одновимірний масив:");
for (int i = 0; i < 5; i++)
{
    A[i] = int.Parse(Console.ReadLine()!);
}
Random r = new Random();
double d = r.NextDouble();
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 4; j++)
    {
        B[i, j] = Math.Round(1.0 + r.NextDouble() * (20.0 - 1.0), 2);
    }
}

Console.WriteLine("Одновимірний масив: ");
foreach (var x in A)
    Console.Write(x + " ");
Console.WriteLine();

Console.WriteLine("Двовимірний масив:");
for (int i = 0; i < 3; i++)
{
    for(int j = 0; j < 4; j++)
    {
        Console.Write($"{B[i, j]}\t");
    }
    Console.WriteLine();
}

//Загальний масимальний елемент в масивах
int maxA = A[0];
for (int i = 1; i < 5; i++)
{
    if (A[i] > maxA)
        maxA = A[i];
}
Console.WriteLine($"Максимальний елемент одновимірного масиву: {maxA}");

double maxB = 0.0;
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 4; j++)
        if (B[i, j] > maxB)
            maxB = B[i, j];
}
Console.WriteLine($"Максимальний елемени двовимірного масиву: {maxB}");

//Загальний мінімальний елемент

int minA = A[0];
for (int i = 1; i < 5; i++)
{
    if (A[i] < minA)
        minA = A[i];
}
Console.WriteLine($"Мінімальний елемент одновимірного масиву: {minA}");

double minB = B[0,0];
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 4; j++)
        if (B[i, j] < minB)
            minB = B[i, j];
}
Console.WriteLine($"Мінімальний елемени двовимірного масиву: {minB}");

//Загальна сума всіх елементів

int sumA = 0;
foreach(var x in A)
{
    sumA += x;
}
Console.WriteLine($"Загальна сума всіх елементів одновимірного масиву: {sumA}");

double sumB = 0;

for(int i = 0; i < 3; i++)
{
    for(int j = 0; j < 4; j++)
    {
        sumB += B[i, j];
    }
}
Console.WriteLine($"Загальна сума всіх елементів двовимірного масиву: {sumB}");

//Загальний добуток

int dobA = 1;
foreach (var x in A)
{
    dobA *= x;
}
Console.WriteLine($"Загальний добуток всіх елементів одновимірного масиву: {dobA}");

double dobB = 1;

for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 4; j++)
    {
        dobB *= B[i, j];
    }
}
Console.WriteLine($"Загальний добуток всіх елементів двовимірного масиву: {dobB}");

// сума парних елементів A

int sumEvenA = 0;

foreach(var x in A)
{
    if (x % 2 == 0)
        sumEvenA += x;
}
Console.WriteLine($"Сума парних елементів A: {sumEvenA}");

double sumEvenB = 0;

for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 4; j++)
    {
        if ((j + 1) % 2 != 0)
        {
            sumEvenB += B[i, j];
        }
    }
}
Console.WriteLine($"Сума непарних стовпців B: {sumEvenB}");