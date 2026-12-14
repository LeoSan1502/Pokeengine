using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace Pokeengine.PokemonClass
{
    public class PokemonNickname
    {
        string speciesname = "grass";
        string pokedexname = "bulbasaur";
        public string? Nickname { get; set; }

        public string NicknameLogic(string SpeciesName)
        {
            if (string.IsNullOrWhiteSpace(Nickname))
            {
                return speciesname;
            }
            return Nickname ?? speciesname;
        }
    }
}