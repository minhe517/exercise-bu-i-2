using System;

class Program
{
    static void Main()
    {
        // 1. Print Hello and Name
        // Ở đây mình điền tên của bạn theo đúng thông tin sinh viên nhé
        Console.WriteLine("--- Task 1 ---");
        Console.WriteLine("Hello: Minh Huệ");
        Console.WriteLine();

        // 2. Sum of Two Numbers
        Console.WriteLine("--- Task 2 ---");
        Console.Write("Input first number for sum: ");
        int numSum1 = int.Parse(Console.ReadLine());
        Console.Write("Input second number for sum: ");
        int numSum2 = int.Parse(Console.ReadLine());
        Console.WriteLine($"Sum: {numSum1 + numSum2}");
        Console.WriteLine();

        // 3. Divide Two Numbers
        Console.WriteLine("--- Task 3 ---");
        Console.Write("Input first number for division: ");
        double numDiv1 = double.Parse(Console.ReadLine());
        Console.Write("Input second number for division: ");
        double numDiv2 = double.Parse(Console.ReadLine());
        Console.WriteLine($"Result: {numDiv1 / numDiv2}");
        Console.WriteLine();

        // 4. Specified Operations Results
        // Áp dụng các biểu thức toán học theo yêu cầu của đề bài
        Console.WriteLine("--- Task 4 ---");
        Console.WriteLine(-1 + 4 * 6); // Expected: 23
        Console.WriteLine((35 + 5) % 7); // Expected: 5
        Console.WriteLine(14 + -4 * 6 / 11); // Expected: 12
        Console.WriteLine(2 + 15 / 6 * 1 - 7 % 2); // Expected: 3
        Console.WriteLine();

        // 5. Swap Two Numbers
        // Sử dụng biến tạm (temp) để hoán đổi giá trị
        Console.WriteLine("--- Task 5 ---");
        Console.Write("Input the First Number : ");
        int first = int.Parse(Console.ReadLine());
        Console.Write("Input the Second Number : ");
        int second = int.Parse(Console.ReadLine());

        int temp = first;
        first = second;
        second = temp;

        Console.WriteLine("After Swapping :");
        Console.WriteLine($"First Number : {first}");
        Console.WriteLine($"Second Number : {second}");

        Console.WriteLine("\nNhấn phím bất kỳ để kết thúc...");
        Console.ReadKey();
    }
}
