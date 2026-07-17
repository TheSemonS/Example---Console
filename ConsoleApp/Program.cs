var index = 0;
for (index = 0; index < 10; index++)
{
    if (index % 2 == 0)
    {
        Console.WriteLine(index);
    }
}

// --------------------------------------------------
Console.WriteLine("Menu");
Console.WriteLine("1. Сложение");
Console.WriteLine("2. Вычитание");
Console.WriteLine("Exit");
Console.Write("Введите число: ");
var input = Console.ReadLine();
Console.Write("Введите число: ");
int.TryParse(Console.ReadLine(), out var number1);
Console.Write("Введите число: ");
int.TryParse(Console.ReadLine(), out var number2);
var result = 0;
if (input == "1")
{
    result = number1 + number2;
}
if (input == "2")
{
    result = number1 - number2;
}

Console.WriteLine($"Вы получили - {result}");
