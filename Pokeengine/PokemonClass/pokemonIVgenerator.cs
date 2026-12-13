using Pokeengine.PokemonClass;
using System;

namespace Pokeengine.PokemonClass
{
    public class IVgenerator
    {
        public Random rndm = new Random();

        // IV and Base Stat totals
        int totalHP;
        int totalAttack;
        int totalSpeed;
        int totalDefense;
        int totalSpecialAttack;
        int totalSpecialDefense;

        // IV generator system's
        int IVspeed;
        int IVdefense;
        int IVattack;
        int IVhp;
        int IVspecialattack;
        int IVspecialdefense;

        public void PokemonIVgenerator()
        {
            IVattack = rndm.Next(0, 32);
            IVspeed = rndm.Next(0, 32);
            IVdefense = rndm.Next(0, 32);
            IVhp = rndm.Next(0, 32);
            IVspecialattack = rndm.Next(0, 32);
            IVspecialdefense = rndm.Next(0, 32);
        }

        public void PokemonIVset()
        {
            var s = DataLoader.LoadPokemon("Bulbasaur").BaseStats;

            // Pokémon ana stat formülleri; tüm işlemler tam sayı tabanlıdır.
            totalHP = ((2 * s.HP + IVhp) * s.Level / 100) + s.Level + 10;
            totalAttack = ((2 * s.Attack + IVattack) * s.Level / 100) + 5;
            totalDefense = ((2 * s.Defense + IVdefense) * s.Level / 100) + 5;
            totalSpecialAttack = ((2 * s.SpecialAttack + IVspecialattack) * s.Level / 100) + 5;
            totalSpecialDefense = ((2 * s.SpecialDefense + IVspecialdefense) * s.Level / 100) + 5;
            totalSpeed = ((2 * s.Speed + IVspeed) * s.Level / 100) + 5;
        }

        public void PokemonIVhire()
        {
            // Bu metot yalnızca mevcut sonuçları görüntüler; IV değerlerini yeniden üretmez.
            Console.WriteLine("SPEED: " + totalSpeed);
            Console.WriteLine("ATTACK: " + totalAttack);
            Console.WriteLine("DEFENSE: " + totalDefense);
            Console.WriteLine("HP: " + totalHP);
            Console.WriteLine("SPECIAL ATTACK: " + totalSpecialAttack);
            Console.WriteLine("SPECIAL DEFENSE: " + totalSpecialDefense);
        }
    }
}