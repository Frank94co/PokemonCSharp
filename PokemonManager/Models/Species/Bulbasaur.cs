using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonManager.Models.Species
{
    public sealed class Bulbasaur : Pokemon
    {
        public override string Species => "Bulbasaur";

        public Bulbasaur(string name, bool isShiny = false)
            : base(name, PokemonType.Grass, 5, 45, 49, 49, isShiny)
        {
        }

        public override Move GetSpecialAttack()
        {
            return new Move("Látigo Cepa", PokemonType.Grass, 45);
        }

        public override double GetAttackMultiplier()
        {
            return !IsFainted &&
                   HealthPercentage <= 100.0 / 3
                ? 1.5
                : 1.0;
        }
    }
}
