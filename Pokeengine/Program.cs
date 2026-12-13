using System;
using Pokeengine;
using Pokeengine.PokemonClass;

namespace Pokeengine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IVgenerator pokemon = new IVgenerator();
            pokemon.PokemonIVgenerator();
            pokemon.PokemonIVset();
            pokemon.PokemonIVhire();
            Console.ReadKey();
        }
    }
}
