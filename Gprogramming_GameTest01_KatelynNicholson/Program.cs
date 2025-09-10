using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gprogramming_GameTest01_KatelynNicholson
{
    internal class Program
    {
        static string charactername = "Meep Moop";
        static string gametitle = "GameTest01";
        static float score = 0f;
        static int health = 100;
        static int shield = 80;
        static float lives = 5;

        static void Main()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Green;

            Console.WriteLine($"Welcome to {gametitle}, here are your stats");
            Console.ReadKey();
            Console.Clear();

            //The HUD, Copy n' Pasta
            DisplayInformation();

            Console.WriteLine("Your Score starts at 0. Continue on to gain more points!");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("You move forward and spot a chest");
            Console.ReadKey();
            Console.WriteLine("You open the chest and Gain Shield");
            Console.ReadKey();

            GainShield(20);
            GainExp(10);
            Console.WriteLine("You gained XP and Sheild");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("+20 Shield");
            Console.ReadKey();
            Console.WriteLine("+10 EXP");
            Console.ReadKey();
            Console.Clear();

            //HUD
            DisplayInformation();
            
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
            TakeDamage(40);
            ShieldDamage(50);

            Console.WriteLine("You hit back with a solid combo");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("+40 EXP");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("The monster left with little health gives one more blow");
            Console.ReadKey();
            Console.Clear();

            GainExp(40.5f);
            TakeDamage(20);
            ShieldDamage(10);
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
            GainHealth(30);

            Console.WriteLine("The monster has been defeated");
            Console.ReadKey();
            Console.WriteLine("It is now the end of the day, Here are your end of the day Stats");
            Console.ReadKey();
            Console.Clear();

            //HUD
            DisplayInformation();

            Console.WriteLine("The End.");
            Console.ReadKey();
        }
        static void DisplayInformation()
        {
            Console.WriteLine("Name           | Health  | Shield   | Lives     | Score  |");
            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,15}", charactername, health, shield, lives, score);
            Console.ReadKey();
            Console.Clear();
        }
        static void TakeDamage(int damageAmount)
        {
            health -= damageAmount;
        }
        static void GainExp(float expAmount)
        {
            score += expAmount;
        }
        static void GainShield(int shieldAmount)
        {
            shield += shieldAmount;
        }
        static void GainHealth(int healthAmount)
        {
            health += healthAmount;
        }
        static void ShieldDamage(int shieldDamage)
        {
            shield -= shieldDamage;
        }
        
    }
}
