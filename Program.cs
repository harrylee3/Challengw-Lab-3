// Write a C# Sharp program that takes a character/symbol and a width
// as input and then displays a triangle of that width, using that number.

int width;
string? symbol;


Console.Write("Enter a character/symbol: ");
symbol = Console.ReadLine();

Console.Write("Enter the width of the triangle: ");
width = Convert.ToInt32(Console.ReadLine());

for (int i = width; i > 0; i--)
{
    for (int j = i; j > 0; j--)
    {
        Console.Write(symbol);
    }
    Console.WriteLine();
}

