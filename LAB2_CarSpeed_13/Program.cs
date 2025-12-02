using System;

public class Car
{
    public static string CheckSpeedStatus(int speed)
    {
        if (speed < 40)
        {
            return "ช้าเกินไป";
        }
        else if (speed < 80)
        {
            return "ความเร็วปลานกลาง";
        }
        else if (speed <= 120)
        {
            return "เร็วควรระวัง";
        }
        else
        {
            return "อันตราย";
        }
    }
}

public class Program
{
    public static void Main()
    {
        Console.Write("Enter Speed: ");
        int speed = Convert.ToInt32(Console.ReadLine());

        string result = Car.CheckSpeedStatus(speed);

        Console.WriteLine(result);
    }
}