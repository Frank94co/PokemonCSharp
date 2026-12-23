using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonManager.Models.Species
{
    public sealed class Squirtle : Pokemon
    {
        public override string Species => "Squirtle";

        public Squirtle(string name, bool isShiny = false)
            : base(name, PokemonType.Water, 5, 44, 48, 65, isShiny)
        {
        }

        public override Move GetSpecialAttack()
        {
            return new Move("Pistola Agua", PokemonType.Water, 40);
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
