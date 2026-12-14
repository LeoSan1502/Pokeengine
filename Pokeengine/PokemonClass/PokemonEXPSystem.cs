using System;
using Pokeengine.Core;

namespace Pokeengine.PokemonClass
{
    public class PokemonEXPsystem // It's useful for now, but whenever a JSON reader is added, it should become useless
    {
       // private void jsonreader()
       // {
       //      var pokemon = DataLoader.LoadPokemon("Bulbasaur")
       // }
        public enum GrowthRates
        {
            erratic,
            fast,
            mediumfast,
            mediumslow,
            slow,
            fluctuating,
        }
        int n = 10;
        long exp = 100;
        int growth_rate_medium_slow_result;

        public static long growth_rate_medium_slow(int level)
        {
            if (level <= 1)
                return 0;
            long n = level;
            return (6 * n * n * n) / 5
            - (15 * n * n)
            + (100 * n)
            - 140;
        }
        public static long growth_rate_medium_fast(int level)
        {
            if (level <= 1)
                return 0;

            long n = level;
            return n * n * n;
        }
        public static long Fast(int level)
        {
            if (level <= 1)
                return 0;

            long n = level;
            return (4 * n * n * n) / 5;
        }
        public static long Slow(int level)
        {
            if (level <= 1)
                return 0;

            long n = level;
            return (5 * n * n * n) / 4;
        }
        public static long Erratic(int level) //BURASI SONRA DEĞİŞECEK!!!
        {
            if (level <= 1)
                return 0;

            long n = level;

            if (n <= 50)
                return n * n * n * (100 - n) / 50;

            if (n <= 68)
                return n * n * n * (150 - n) / 100;

            if (n <= 98)
                return n * n * n * ((1911 - 10 * n) / 3) / 500;

            return n * n * n * (160 - n) / 100;
        }
        public static long Fluctuating(int level) //DEĞİŞECEK
        {
            if (level <= 1)
                return 0;

            long n = level;

            if (n <= 15)
                return n * n * n * ((n + 1) / 3 + 24) / 50;

            if (n <= 36)
                return n * n * n * (n + 14) / 50;

            return n * n * n * (n / 2 + 32) / 50;
        }
    }
}

