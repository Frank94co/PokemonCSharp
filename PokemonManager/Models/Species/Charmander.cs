using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonManager.Models.Species
{
    public sealed class Charmander : Pokemon
    {
        public override string Species => "Charmander";

        public Charmander(string name, bool isShiny = false)
            : base(name, PokemonType.Fire, 5, 39, 52, 43, isShiny)
        {
        }

        public override Move GetSpecialAttack()
        {
            return new Move("Ascuas", PokemonType.Fire, 40);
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
