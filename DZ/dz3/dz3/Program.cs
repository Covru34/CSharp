using System.Text;
using System.Globalization;


Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Введіть 5 імен:");
string[] arr = new string[5];
var ukComparer = StringComparer.Create(new CultureInfo("uk-UA"), ignoreCase: true);
Array.Sort(arr, ukComparer);
for (int i = 0; i < 5; i++)
{
    arr[i] = Console.ReadLine();
}
Array.Sort(arr);
for (int i = 0; i < 5; i++)
{
    Console.WriteLine(arr[i]);
}