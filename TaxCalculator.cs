using System;

public class Program
{
    public static void Main()
    {
        // Collect the bill amount and tip percentage
        Console.Write("How much is the bill?");
        decimal billAmount = Convert.ToDecimal(Console.ReadLine());
        Console.Write("How much percentage of tip are you wanting to leave?");
        decimal tipPercent = Convert.ToDecimal(Console.ReadLine());
         // Display the entered values
        Console.WriteLine($"Your bill: {billAmount}\nTip Percent: {tipPercent}");
         // Calculate the tip and total
        decimal tipValue = billAmount * (tipPercent / 100);
        decimal totalValue = billAmount + tipValue;
         // Display the value
        Console.WriteLine($"Your grand total including tip is {totalValue}");
    }
}
