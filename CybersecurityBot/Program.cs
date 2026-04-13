using System;
using System.Media;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        Console.Title = "Cybersecurity Awareness Bot";

        
        try
        {
            SoundPlayer player = new SoundPlayer("greeting.wav");
            player.Play();
        }
        catch
        {
            Console.WriteLine("Voice greeting could not play.");
        }

        ShowASCII();

       
        Console.Write("\nEnter your name: ");
        string name = Console.ReadLine();

        
        while (string.IsNullOrWhiteSpace(name))
        {
            Console.Write("Name cannot be empty. Please enter your name: ");
            name = Console.ReadLine();
        }

        Console.Clear();
        ShowASCII();

        Console.WriteLine($"\nHello, {name}! Welcome to the Cybersecurity Awareness Bot.\n");

        
        while (true)
        {
            Console.Write("\nAsk me something (or type 'exit'): ");
            string input = Console.ReadLine().ToLower();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("I didn’t quite understand that. Could you rephrase?");
                continue;
            }

            if (input == "exit")
            {
                Console.WriteLine("Goodbye! Stay safe online.");
                break;
            }

            Respond(input);
        }
    }

    static void ShowASCII()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;

        Console.WriteLine("=======================================");
        Console.WriteLine("   CYBERSECURITY AWARENESS CHATBOT   ");
        Console.WriteLine("=======================================");

        Console.ResetColor();
    }

    static void Respond(string input)
    {
        if (input.Contains("how are you"))
        {
            Console.WriteLine("I am good! Ready to help you stay safe online.");
        }
        else if (input.Contains("purpose"))
        {
            Console.WriteLine("My purpose is to teach you about cybersecurity and staying safe online.");
        }
        else if (input.Contains("password"))
        {
            Console.WriteLine("Use strong passwords with letters, numbers, and symbols. Never share them.");
        }
        else if (input.Contains("phishing"))
        {
            Console.WriteLine("Phishing is when scammers trick you into giving personal info through fake emails or links.");
        }
        else if (input.Contains("browsing"))
        {
            Console.WriteLine("Always use secure websites (https) and avoid clicking suspicious links.");
        }
        else
        {
            Console.WriteLine("I didn’t quite understand that. Could you rephrase?");
        }
    }
}
