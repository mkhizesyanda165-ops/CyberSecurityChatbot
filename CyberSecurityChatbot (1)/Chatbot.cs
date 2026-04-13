using System;
using System.Threading;

public class Chatbot
{
    private User user;

    public void StartChat()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("\nEnter your name: ");
        string name = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(name))
        {
            Console.Write("Name cannot be empty. Please enter your name: ");
            name = Console.ReadLine();
        }

        user = new User { Name = name };

        Console.Clear();
        Utils.DisplayLogo();

        TypeEffect($"Hello {user.Name}! Welcome to the Cybersecurity Awareness Bot.\n");

        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\nYou: ");
            string input = Console.ReadLine().ToLower();

            if (string.IsNullOrWhiteSpace(input))
            {
                DefaultResponse();
                continue;
            }

            if (input.Contains("exit"))
                break;

            Respond(input);
        }
    }

    private void Respond(string input)
    {
        Console.ForegroundColor = ConsoleColor.Green;

        if (input.Contains("how are you"))
            TypeEffect("I'm just code, but I'm here to help you stay safe online!");

        else if (input.Contains("purpose"))
            TypeEffect("My purpose is to educate you about cybersecurity and keep you safe online.");

        else if (input.Contains("what can i ask"))
            TypeEffect("You can ask me about passwords, phishing, and safe browsing.");

        else if (input.Contains("password"))
            TypeEffect("Use strong passwords with letters, numbers, and symbols. Never share them.");

        else if (input.Contains("phishing"))
            TypeEffect("Phishing is when attackers trick you into giving personal info. Always verify links.");

        else if (input.Contains("browsing"))
            TypeEffect("Use secure websites (https), avoid suspicious downloads, and keep software updated.");

        else
            DefaultResponse();
    }

    private void DefaultResponse()
    {
        Console.ForegroundColor = ConsoleColor.Red;
        TypeEffect("I didn't quite understand that. Could you rephrase?");
    }

    private void TypeEffect(string message)
    {
        foreach (char c in message)
        {
            Console.Write(c);
            Thread.Sleep(20);
        }
        Console.WriteLine();
    }
}
