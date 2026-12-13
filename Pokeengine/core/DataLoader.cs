using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pokeengine.PokemonClass;
    public static class DataLoader
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        private static readonly Dictionary<string, PokemonData> pokemonCache = new();

        public static T Load<T>(string path)
        {
            using var stream = File.OpenRead(path);
            return JsonSerializer.Deserialize<T>(stream, Options)
                   ?? throw new InvalidDataException(path + " okunamadı");
        }

        public static PokemonData LoadPokemon(string name)
        {
            if (pokemonCache.TryGetValue(name, out var cached)) return cached;

            string path = $"Data/Pokemon/{name}/{name}.json";
            var file = Load<Dictionary<string, JsonElement>>(path);

            var data = new PokemonData
            {
                Info = Read<PokemonInfo>(file, name + "_INFO", path),
                BaseStats = Read<PokemonBaseStats>(file, name + "_BASE_STATS", path)
            };
            pokemonCache[name] = data;
            return data;
        }

        private static T Read<T>(Dictionary<string, JsonElement> file, string key, string path)
        {
            if (!file.TryGetValue(key, out var element))
                throw new InvalidDataException($"{path} içinde '{key}' bloğu yok.");
            return element.Deserialize<T>(Options)!;
        }
    }
