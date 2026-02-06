Console.Write("Введите x: ");
double x = Convert.ToDouble(Console.ReadLine());

double summa = 0;

for (int i = 1; i <= 10; i++)
{
    int stepen = 11 - i;
    
    summa = summa + i * Math.Pow(x, stepen);
}

summa = summa + 11;

Console.WriteLine("Результат: " + summa);