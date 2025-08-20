using System;

class Program
{
    static void Main(string[] args)
    {
        // Bước 1: Khai báo một chuỗi
        string str = "lap trinh Csharp co ban";

        Console.WriteLine("Chuỗi hiện tại: " + str);

        // Bước 2: Nhập ký tự cần đếm
        Console.Write("Nhập ký tự cần đếm: ");
        char c = Console.ReadKey().KeyChar;
        Console.WriteLine();

        // Bước 3 + 4: Gọi phương thức đếm
        int count = CountChar(str, c);

        // Bước 5: In kết quả
        Console.WriteLine($"Ký tự '{c}' xuất hiện {count} lần trong chuỗi.");
    }

    // Phương thức đếm số lần xuất hiện ký tự
    static int CountChar(string str, char c)
    {
        int count = 0;
        for (int i = 0; i < str.Length; i++)
        {
            if (str[i] == c)
            {
                count++;
            }
        }
        return count;
    }
}
