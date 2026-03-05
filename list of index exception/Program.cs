using System;
public class Program

{
    public static void Main()
    {
        List<string> list = new List<string> { "blue", "black", "green" };
        try
        {
            Console.WriteLine(list[3]);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine("Invalid index");
        }
        finally
        {
            Console.WriteLine("The given index is out of range. Please provide a valid index.");
        }
    }
}