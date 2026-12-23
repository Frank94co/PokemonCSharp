using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonManager.Models
{
    public sealed record Move
    {
        public string Name { get; }
        public PokemonType Type { get; }
        public int Power { get; }

        public Move(string name, PokemonType type, int power)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Nombre inválido.", nameof(name));

            if (!Enum.IsDefined(type))
                throw new ArgumentOutOfRangeException(nameof(type));

            if (power <= 0 || power > 250)
                throw new ArgumentOutOfRangeException(nameof(power));

            Name = name.Trim();
            Type = type;
            Power = power;
        }
    }
}
