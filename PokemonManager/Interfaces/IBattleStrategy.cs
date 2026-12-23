using PokemonManager.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonManager.Interfaces
{
    public interface IBattleStrategy
    {
        Move ChooseMove(IBattleParticipant attacker, IBattleParticipant defender);
    }
}
