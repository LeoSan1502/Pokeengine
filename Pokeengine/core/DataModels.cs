using System.Text.Json.Serialization;

namespace Pokeengine.PokemonClass
{
    public enum StatType { NONE, ATTACK, DEFENSE, SPEED, SPECIAL_ATTACK, SPECIAL_DEFENSE }

    public class NatureData
    {
        public StatType IncreasedStat { get; set; }
        public StatType DecreasedStat { get; set; }
    }

    public class PokemonInfo
    {
        public float MaleGenderRate { get; set; }
        public float FemaleGenderRate { get; set; }
        public int BaseFriendship { get; set; }
        public string Type { get; set; } = "";
        public int CatchRate { get; set; }
        public string LevelingRate { get; set; } = "";
        public string Ability { get; set; } = "";

        [JsonPropertyName("Hidden_Ability")]
        public string HiddenAbility { get; set; } = "";
    }

    public class PokemonBaseStats
    {
        public int Level { get; set; }
        public int HP { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int Speed { get; set; }

        [JsonPropertyName("SPECIAL_ATTACK")]
        public int SpecialAttack { get; set; }

        [JsonPropertyName("SPECIAL_DEFENSE")]
        public int SpecialDefense { get; set; }
    }

    // Bir Pokémon dosyasındaki iki bloğu birlikte tutar
    public class PokemonData
    {
        public PokemonInfo Info { get; set; } = new();
        public PokemonBaseStats BaseStats { get; set; } = new();
    }
}