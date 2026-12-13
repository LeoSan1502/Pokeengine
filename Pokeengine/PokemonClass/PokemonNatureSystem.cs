using System.Collections.Generic;

namespace Pokeengine.PokemonClass
{
    public class PokemonNatureSystem
    {
        public enum PokemonNature
        {
            Hardy = 1,
            Docile = 2,
            Serious = 3,
            Bashful = 4,
            Quirky = 5,
            Adamant = 6,
            Lonely = 7,
            Brave = 8,
            Naughty = 9,
            Bold = 10,
            Relaxed = 11,
            Impish = 12,
            Lax = 13,
            Timid = 14,
            Jolly = 15,
            Hasty = 16,
            Naive = 17,
            Modest = 18,
            Mild = 19,
            Quiet = 20,
            Rash = 21,
            Calm = 22,
            Gentle = 23,
            Sassy = 24,
            Careful = 25,
        }

        public Random rndm = new Random();
        public int RandomNatureGenerate;
        public void randomnaturegenerator()
        {
            RandomNatureGenerate = rndm.Next(0, 26);
            PokemonNature nature = (PokemonNature)RandomNatureGenerate;
        }

        // Dosya bir kez okunur, sonra hafızadan kullanılır
        private readonly Dictionary<PokemonNature, List<NatureData>> natures =
            DataLoader.Load<Dictionary<PokemonNature, List<NatureData>>>("Data/natures.json");


        public float NatureMultiplier(PokemonNature n, StatType stat)
        {
            var d = natures[n][0];
            if (d.IncreasedStat == stat) return 1.1f;
            if (d.DecreasedStat == stat) return 0.9f;
            return 1f;
        }
    }
}