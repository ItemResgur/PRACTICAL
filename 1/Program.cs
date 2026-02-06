
Console.Write("Введите x: ");

string input = Console.ReadLine();
double x = Convert.ToDouble(input);

double e_v_stepeni = Math.Exp(x);        
double skobka_v_stepeni = Math.Pow(1 + x, x); 


double otvet = e_v_stepeni - x - 2 + skobka_v_stepeni;

Console.WriteLine("Результат: " + otvet);




Console.WriteLine("---------Задание 2--------");




Console.Write("Введите катет a: ");
double a = Convert.ToDouble(Console.ReadLine());

Console.Write("Введите катет b: ");
double b = Convert.ToDouble(Console.ReadLine());

double c = Math.Sqrt(a * a + b * b);

double perimetr = a + b + c;

double ploshad = (a * b) / 2;

Console.WriteLine("--- Результаты ---");
Console.WriteLine("Гипотенуза: " + c);
Console.WriteLine("Периметр: " + perimetr);
Console.WriteLine("Площадь: " + ploshad);