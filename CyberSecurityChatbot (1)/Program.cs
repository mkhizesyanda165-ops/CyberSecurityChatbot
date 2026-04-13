using System;
using System.Media;

class Program
{
    static void Main(string[] args)
    {
        Console.Title = "Cybersecurity Awareness Bot";

        Utils.PlayGreeting();
        Utils.DisplayLogo();

        Chatbot bot = new Chatbot();
        bot.StartChat();
    }
}
