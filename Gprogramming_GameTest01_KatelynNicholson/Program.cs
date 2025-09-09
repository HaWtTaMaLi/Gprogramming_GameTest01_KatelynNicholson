using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gprogramming_GameTest01_KatelynNicholson
{
    internal class Program
    {
        static void Main()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Green;

            string charactername = "Meep Moop";
            string gametitle = "GameTest01";
            float score = 0f;
            int health = 100;
            int shield = 80;
            float lives = 5;

            Console.WriteLine($"Welcome to {gametitle}, here are your stats");
            Console.ReadKey();
            Console.Clear();

            //The HUD, Copy n' Pasta
            Console.WriteLine("Name          | Health   | Shield   | Lives   | Score  |");
            Console.ReadKey();
            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}", charactername, health, shield, lives, score);
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Your Score starts at 0. Continue on to gain more points!");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("You move forward and spot a chest");
            Console.ReadKey();
            Console.WriteLine("You open the chest and Gain Shield");
            Console.ReadKey();

            shield = shield + 20;
            score = score + 10;
            Console.WriteLine("You gained XP and Sheild");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("+20 Shield");
            Console.ReadKey();
            Console.WriteLine("+10 EXP");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Name          | Health  | Shield    | Lives  | Score  |");
            Console.ReadKey();
            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}", charactername, health, shield, lives, score);
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("As you walk you bump into a monster who seems agitated that you are there");
            Console.ReadKey();
            Console.WriteLine("The monster starts a fight!");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("The monster attacks first! hitting you and damaging both your health and sheild");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("-40 Health");
            Console.ReadKey();
            Console.WriteLine("-50 Shield");
            Console.ReadKey();
            Console.Clear();
            health = health - 40;
            shield = shield - 50;

            Console.WriteLine("You hit back with a solid combo");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("+40 EXP");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("The monster left with little health gives one more blow");
            Console.ReadKey();
            Console.Clear();

            score = score + 40.5f;
            health = health - 20;
            shield = shield - 10;
            Console.WriteLine("-20 Health");
            Console.ReadKey();
            Console.WriteLine("-10 Shield");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("You finish Him with your final Hit");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("+21.5 EXP");
            Console.ReadKey();
            Console.WriteLine("+30 Health");
            Console.ReadKey();
            Console.Clear();
            health = health + 30;

            Console.WriteLine("The monster has been defeated");
            Console.ReadKey();
            Console.WriteLine("It is now the end of the day, Here are your end of the day Stats");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Name           | Health  | Shield   | Lives     | Score  |");
            Console.ReadKey();
            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,15}", charactername, health, shield, lives, score);
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("The End.");
            Console.ReadKey();
        }
    }
}
