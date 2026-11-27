using System;

namespace ArenaManager
{

    public class Hero
    {

        public string name;
        public int hp;
        public int power;
        public int wins;

        static Random rnd = new Random();

        public Hero(string name, int hp, int power)
        {
            this.name = name;
            this.hp = hp;
            this.power = power;
            this.wins = 0;
        
        }

        public void ShowInfo()
        {
            Console.WriteLine(name + " | can: " + hp + " | güc: " + power + " | kazanma: " + wins);
        
        }

        public void TakeDamage(int amount)
        {
            hp = hp - amount;
            if (hp < 0)
            
            {
                hp = 0;
        
            }
        
        }

        public void Heal()
        
        {
            hp = 100;
        

        }

        public bool IsAlive()
        {
            return hp > 0;
        
        }

        public void Attack(Hero target)
        {
            int damage = power + rnd.Next(-5, 6);
            if (damage < 1)
        
            {
                damage = 1;
            
            }

            target.TakeDamage(damage);
            Console.WriteLine(name + " vurdu " + target.name + ": -" + damage + " (" + target.name + " can: " + target.hp + ")");
        
        }

    }

}