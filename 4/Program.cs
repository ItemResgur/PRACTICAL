try 
{
    Console.WriteLine("--- Таблица значений F(x) = 2*tg(x/2) + 1/x ---");
    
    Console.Write("Введите начало отрезка a: ");
    double a = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите конец отрезка b: ");
    double b = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите шаг h: ");
    double h = Convert.ToDouble(Console.ReadLine());

    Console.WriteLine("-------------------------");
    Console.WriteLine("|    x    |    F(x)     |");
    Console.WriteLine("-------------------------");

    for (double x = a; x <= b; x += h)
    {
        if (x == 0) {
            Console.WriteLine($"| {x,7:F2} | Ошибка: x=0 |");
            continue;
        }

        double fx = 2 * Math.Tan(x / 2) + 1 / x;
        
        Console.WriteLine($"| {x,7:F2} | {fx,10:F4} |");
    }
    Console.WriteLine("-------------------------");
}
catch (Exception ex) 
{
    Console.WriteLine("Произошла ошибка: " + ex.Message);
}










Console.WriteLine("----------------2---------------");








Console.WriteLine("--- Вычисление arctg(x) через ряд Тейлора ---");

Console.Write("Введите x_нач (|x|>1): ");
double xStart = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите x_кон: ");
double xEnd = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите шаг dx: ");
double dx = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите точность eps: ");
double eps = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("\n|    x    |  Результат  | Слагаемых |");
Console.WriteLine("-------------------------------------");

for (double x = xStart; x <= xEnd; x += dx)
{
    double sum = Math.PI / 2;
    double term;
    int n = 0;

    do
    {

        double power = 2 * n + 1;
        term = Math.Pow(-1, n + 1) / (power * Math.Pow(x, power));
        
        sum += term;
        n++;
        
    } while (Math.Abs(term) > eps); 

    Console.WriteLine($"| {x,7:F2} | {sum,11:F6} | {n,9} |");
}