
Console.Write("Введите число минут: ");
double a = Convert.ToDouble(Console.ReadLine());

double i;
i = a % 5;

if (i < 3)
{
    Console.WriteLine($"Сейчас зелёный.");
}
else if (i < 5)
{
    Console.WriteLine($"Сейчас красный.");
}