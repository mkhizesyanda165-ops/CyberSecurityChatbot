using System;
using System.Media;

public static class Utils
{
    public static void PlayGreeting()
    {
        try
        {
            SoundPlayer player = new SoundPlayer("greeting.wav");
            player.PlaySync();
        }
        catch
        {
            Console.WriteLine("Audio file not found.");
        }
    }

    public static void DisplayLogo()
    {
        Console.ForegroundColor = ConsoleColor.Blue;

        Console.WriteLine(@"
=========================================
   CYBERSECURITY AWARENESS BOT
=========================================
        [ 🔒 Stay Safe Online 🔒 ]
=========================================
");
    }
}
