Console.Write("Введите x: ");
double x = Convert.ToDouble(Console.ReadLine());
double f;

if (x > -4)
{
    f = Math.Cos(2 * x) + 9;
}
else
{
    f = -Math.Cos(x) / (x - 9);
}

Console.WriteLine("Результат " + f);







Console.WriteLine("------------2-----");




Console.WriteLine("Что переводим? (1 - из радиан в градусы, 2 - из градусов в радианы)");
int vibor = Convert.ToInt32(Console.ReadLine());

Console.Write("Введите значение: ");
double chislo = Convert.ToDouble(Console.ReadLine());
double otvet = 0;

if (vibor == 1)
{
    otvet = chislo * 180 / Math.PI;
    Console.WriteLine("В градусах это: " + otvet);
}
else
{
    otvet = chislo * Math.PI / 180;
    Console.WriteLine("В радианах это: " + otvet);
}


Console.WriteLine("------------3-----");

Console.Write("Введите целое число N: ");
int N = Convert.ToInt32(Console.ReadLine());

int k = N / 4; 

int ostatok = N % 4;

switch (ostatok)
{
    case 0:
        Console.WriteLine("Ответ: N=4*" + k);
        break;

    case 1:
        Console.WriteLine("Ответ: N=4*" + k + "+1");
        break;

    case 2:
        Console.WriteLine("Ответ: N=4*" + k + "+2");
        break;

    case 3:
        Console.WriteLine("Ответ: N=4*" + k + "+3");
        break;
}