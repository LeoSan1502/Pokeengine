using System;
using System.Collections.Generic;
using System.Text;

namespace Pokeengine.PokemonClass
{
    public class ShinyPokemonSystem
    {
        int ShinyPokemon = 0;
        int shinypokemondecision;
        bool shinypokemonresults;
        private Random rndm = new Random();
        public void shinypokemongenerator()
        {
            ShinyPokemon = rndm.Next(0, 4096);
            shinypokemondecision = ShinyPokemon;
        }
        public void ShinyResults()
        {
            if (shinypokemondecision == 0)
            {
                shinypokemonresults = true;
            }
            else if (shinypokemondecision != 0)
            {
                shinypokemonresults = false;
            }
        }
    }
}
