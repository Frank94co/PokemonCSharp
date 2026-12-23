using PokemonManager.Interfaces;
using PokemonManager.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonManager.Items
{
    public sealed class OranBerry : IHeldItem
    {
        private bool _consumed;

        public string Name => "Baya Aranja";

        public bool TryActivate(Pokemon holder)
        {
            ArgumentNullException.ThrowIfNull(holder);

            if (_consumed || holder.IsFainted || holder.HealthPercentage > 0.5)
            {
                return false;
            }

            holder.Heal(10);
            _consumed = true;
            Console.WriteLine($"¡{holder.Name} consumió una {Name}!");
            return true;
        }
    }
}
