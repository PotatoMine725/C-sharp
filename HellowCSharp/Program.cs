using System;

class Program {

    static void RandRoll()
    {
        Random rand = new Random();
        int roll = rand.Next(1, 7); // Generates a random number between 1 and 6
        Console.WriteLine($"You rolled a {roll}");
     }
    static void Main(string[] args)
    {
        Console.WriteLine("Xin chào từ VS Code!");
        RandRoll();
        Console.WriteLine("Chương trình đã kết thúc.");
    }
}