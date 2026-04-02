using System;
namespace Töö2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
        }
        internal class GameObject //Kas see peaks olema internal? // jah sest kõike seda koodi ei ole vaja kuskil viidata
        {// GameObject on enda class mida pole kuskil mujal vaja viidata vaid jääb nii nagu on
            public string Name;

            public void Spawn()
            {
                Console.WriteLine(Name + " Spawned");
            }
            //Kas private sobib siia?// ei sest classi "Player" viidatakse teises classis ja privatega ei saa seda viidata teises classis
            public class Player : GameObject
            {
                public void Move()
                {
                    Console.WriteLine(Name + " Is moving");
                }
            }
            //kas protected sobib siia? //protected ei sobi siia kuna seda on vaja kutsuda esile teises classis
            public class Enemy : GameObject
            {
                public void Attack()
                {
                    Console.WriteLine(Name + " attacks");
                }
            }
            //kas private class töötab siin?
            //private class ei sobi siia sest classi "GameHelper" on vaja viidata teises classis
            public class GameHelper
            {
                public static void Help()
                {
                    Console.WriteLine("Helping game...");
                }
            }
            class Program
            {
                static void Main()
                {
                    Player p = new Player();
                    p.Name = "Hero";
                    p.Spawn();
                    p.Move();

                    Enemy e = new Enemy();
                    e.Name = "Goblin";
                    e.Spawn();
                    e.Attack();

                    Boss b = new Boss();
                    b.Name = "Dragon";
                    b.Spawn();
                    b.SpecialAttack();

                    GameHelper.Help();
                }
            }
        }
    }
}
