using System;
using ArenaManager;

namespace ArenaApp
{

    class Program
    {

        static void Main(string[] args)
        {

            Hero[] heroes = new Hero[5];
            heroes[0] = new Hero("Nisa", 100, 15);
            heroes[1] = new Hero("Berk", 100, 14);
            heroes[2] = new Hero("Demir", 100, 18);
            heroes[3] = new Hero("Emir", 100, 12);
            heroes[4] = new Hero("Efe", 100, 16);

            while (true)

            {

                Console.WriteLine();
                Console.WriteLine("1) liste 2) Düello 3) can ver 4) şampiyon");
                Console.WriteLine("0) çık");
                Console.Write("> ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {

                    Console.WriteLine("Lutfen bir sayi gir!");
                    continue;

                }

                switch (choice)
                {

                    case 1:
                        for (int i = 0; i < heroes.Length; i++)
                        {

                            Console.Write(i + ") ");
                            heroes[i].ShowInfo();
                        }

                        break;

                    case 2:
                        Console.Write("Hero 1 (0-4)? ");
                        if (!int.TryParse(Console.ReadLine(), out int first))
                        {

                            Console.WriteLine("Gecersiz sayi!");
                            break;

                        }

                        Console.Write("Hero 2 (0-4)? ");
                        if (!int.TryParse(Console.ReadLine(), out int second))
                        {

                            Console.WriteLine("Gecersiz sayi!");
                            break;

                        }

                        if (first < 0 || first > 4 || second < 0 || second > 4)
                        {

                            Console.WriteLine("Numara 0 ile 4 arasinda olmali!");
                            break;

                        }

                        if (first == second)
                        {

                            Console.WriteLine("Bir kahraman kendisiyle dovusemez!");
                            break;

                        }

                        Hero a = heroes[first];
                        Hero b = heroes[second];

                        if (!a.IsAlive() || !b.IsAlive())
                        {
                            Console.WriteLine("Biri olu! Once Heal yap (3).");
                            break;

                        }

                        while (a.IsAlive() && b.IsAlive())
                        {

                            a.Attack(b);
                            if (b.IsAlive())
                            {
                                b.Attack(a);
                            
                            }

                        }

                        if (a.IsAlive())
                        {
                            a.wins++;
                            Console.WriteLine(a.name + " kazandi! (wins: " + a.wins + ")");

                        }
                        else
                        {
                            b.wins++;
                            Console.WriteLine(b.name + " kazandi! (wins: " + b.wins + ")");
                        
                        }
                        break;

                    case 3:
                        for (int i = 0; i < heroes.Length; i++)
                        {
                            heroes[i].Heal();
                        
                        }
                        Console.WriteLine("Herkes iyilesti!");
                        break;

                    case 4:
                        int best = 0;
                        for (int i = 1; i < heroes.Length; i++)
                        {
                            if (heroes[i].wins > heroes[best].wins)
                            {
                                best = i;
                            }
                        
                        }
                        Console.WriteLine("Sampiyon: " + heroes[best].name + " (wins: " + heroes[best].wins + ")");
                        break;

                    case 0:
                        Console.WriteLine("Gorusuruz!");
                        return;

                    default:
                        Console.WriteLine("Gecersiz secim!");
                        break;
                
                }
            
            }
        
        }
    
    }

}