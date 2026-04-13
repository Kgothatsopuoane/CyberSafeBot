using System;
using System.Threading;

namespace CyberSafeBot
{
    internal class Chatbot

    {
        private string userName;

        public void DisplayLogo()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("====================================");
            Console.WriteLine("   CYBER SAFE BOT - STAY PROTECTED  ");
            Console.WriteLine("====================================");
            Console.WriteLine("      [🔒]  [🛡️]  [💻]              ");
            Console.WriteLine("====================================");

            Console.ResetColor();
        }

        public void StartChat()
        {
            Console.Write("\nEnter your name: ");
            userName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(userName))
            {
                userName = "User";
            }

            TypeEffect($"\nHello {userName}! Welcome to CyberSafe Bot.");
            TypeEffect("Ask me anything about cybersecurity.\n");

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("\nYou: ");
                Console.ResetColor();

                string input = Console.ReadLine().ToLower();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("⚠️ Please enter a valid question.");
                    continue;
                }

                Respond(input);
            }
        }

        private void Respond(string input)
        {
            if (input.Contains("how are you"))
            {
                TypeEffect("I'm just a bot, but I'm here to keep you safe online!");
            }
            else if (input.Contains("purpose"))
            {
                TypeEffect("My purpose is to educate you about cybersecurity.");
            }
            else if (input.Contains("what can i ask"))
            {
                TypeEffect("You can ask about passwords, phishing, and safe browsing.");
            }
            else if (input.Contains("password"))
            {
                TypeEffect("Use strong passwords with symbols, numbers, and avoid personal info.");
            }
            else if (input.Contains("phishing"))
            {
                TypeEffect("Be careful of suspicious emails asking for personal info.");
            }
            else if (input.Contains("safe browsing"))
            {
                TypeEffect("Always check website URLs and avoid clicking unknown links.");
            }
            else if (input.Contains("exit"))
            {
                TypeEffect("Goodbye! Stay safe online.");
                Environment.Exit(0);
            }
            else
            {
                TypeEffect("I didn't quite understand that. Could you rephrase?");
            }
        }

        private void TypeEffect(string message)
        {
            foreach (char c in message)
            {
                Console.Write(c);
                Thread.Sleep(30);
            }
            Console.WriteLine();
        }
    }
}