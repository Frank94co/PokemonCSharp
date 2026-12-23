using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonManager.Models
{
    public class PokemonTeam
    {
        public const int MaxTeamSize = 6;
        private readonly List<Pokemon> _members = new();
        public string TrainerName { get; }

        public IReadOnlyList<Pokemon> Members => _members.AsReadOnly();

        public int Count => _members.Count;

        public int TotalPower =>  _members.Sum(pokemon => pokemon.Power);

        public PokemonTeam(string trainerName)
        {
            if (string.IsNullOrWhiteSpace(trainerName))
                throw new ArgumentException("Nombre de entrenador inválido.", nameof(trainerName));

            TrainerName = trainerName.Trim();
        }

        public void AddPokemon(Pokemon pokemon)
        {
            ArgumentNullException.ThrowIfNull(pokemon);

            if (_members.Contains(pokemon))
                throw new InvalidOperationException("El Pokémon ya pertenece al equipo.");

            if (_members.Count >= MaxTeamSize)
                throw new InvalidOperationException( "El equipo está completo.");

            _members.Add(pokemon);
        }

        public bool RemovePokemon(Pokemon pokemon)
        {
            ArgumentNullException.ThrowIfNull(pokemon);
            return _members.Remove(pokemon);
        }
    }
}
