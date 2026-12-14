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

        public Gender CalculateGender(double maleRatio)
        {
            if (maleRatio < 0)
                return Gender.Genderless;

            if (maleRatio > 100)
                throw new ArgumentOutOfRangeException(nameof(maleRatio), "The gender ratio should be between 0-100 or negative for genderless.");

            double roll = _rng.NextDouble() * 100.0;
            return roll < maleRatio ? Gender.Male : Gender.Female;
        }
        public void gendergive()
        {
        }
    }
}
