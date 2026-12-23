using PokemonManager.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonManager.Interfaces
{
    public interface IHeldItem
    {
        string Name { get; }
        bool TryActivate(Pokemon holder);
    }
}
