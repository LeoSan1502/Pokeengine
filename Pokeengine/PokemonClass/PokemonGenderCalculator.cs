using System;

namespace Pokeengine.PokemonClass
{
    public enum Gender
    {
        Male,
        Female,
        Genderless
    }

    internal class PokemonGenderCalculator
    {
        private static readonly Random _rng = new Random();

        // maleRatio, erkek olma olasılığını yüzde olarak ifade eder.
        // Negatif değer cinsiyetsiz Pokémon anlamına gelir.
        public Gender CalculateGender(double maleRatio)
        {
            if (maleRatio < 0)
                return Gender.Genderless;

            if (maleRatio > 100)
                throw new ArgumentOutOfRangeException(nameof(maleRatio), "Cinsiyet oranı 0-100 arasında veya cinsiyetsiz için negatif olmalıdır.");

            double roll = _rng.NextDouble() * 100.0;
            return roll < maleRatio ? Gender.Male : Gender.Female;
        }
        public void gendergive()
        {

        }
    }
}
