using System.Timers;

vusing System;
using System.Timers;

class Program
{
    static void Main()
    {
        Timer timer = new Timer(1000);

        timer.Elapsed += OnTimedEvent;
        timer.AutoReset = true;
        timer.Enabled = true;

        Console.WriteLine("Нажми Enter, чтобы остановить часы...");
        Console.ReadLine();
    }

    private static void OnTimedEvent(Object source, ElapsedEventArgs e)
    {
        Console.Clear();
        Console.WriteLine("Текущее время: " + DateTime.Now.ToString("HH:mm:ss"));
    }
}