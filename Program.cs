using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberSafeBot
{


    class Program
    {
        static void Main()
        {
            Console.Title = "CyberSafe Bot";

            AudioPlayer.PlayGreeting();
            Chatbot bot = new Chatbot();

            bot.DisplayLogo();
            bot.StartChat();

            Console.ReadLine();
        }
    }
}