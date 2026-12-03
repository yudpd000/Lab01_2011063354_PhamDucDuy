Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Chương trình nhập 3 số nguyên");

int a = 0, b = 0, c = 0;

Console.Write("Nhập số a: ");
bool checkA = int.TryParse(Console.ReadLine(), out a);

Console.Write("Nhập số b: ");
bool checkB = int.TryParse(Console.ReadLine(), out b);

Console.Write("Nhập số c: ");
bool checkC = int.TryParse(Console.ReadLine(), out c);

if (checkA && checkB && checkC)
{
    int tong = a + b + c;
    int tich = a * b * c;
    int TBC = tong / 3;
    int max = a;
    int min = a;

    if (b > max)
    {
        max = b;
    }
    if (c > max)
    {
        max = c;
    }

    if (b < min)
    {
        min = b;
    }
    if (c < min)
    {
        min = c;
    }

    Console.WriteLine($"Tổng và tích 3 số là: {tong}, {tich}");
    Console.WriteLine($"TBC 3 số là: {TBC}");
    Console.WriteLine($"GTLN và GTNN của 3 số là: {max}, {min}");
}
else
{
    Console.WriteLine("Check lại các giá trị");
}
