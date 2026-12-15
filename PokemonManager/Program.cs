using PokemonManager.Models;
using PokemonManager.Services;

Console.WriteLine("=== POKÉMON MANAGER ===");

Pokemon chimchar = new Pokemon(
    "Chimchar",
    PokemonType.Fire,
    10,
    40,
    15,
    10,
    false
);

Pokemon turtwig = new Pokemon(
    "Turtwig",
    PokemonType.Grass,
    10,
    55,
    14,
    15,
    false
);

chimchar.ShowInfo();

Console.WriteLine();

turtwig.ShowInfo();

BattleService battleService = new BattleService();

Pokemon winner = battleService.RunBattle(
    chimchar,
    turtwig
);

Console.WriteLine("\n=== RESULTADO ===");
Console.WriteLine($"Ganador: {winner.Name}");

winner.ShowHealthBar();

Console.WriteLine("\nVisitando el Centro Pokémon...");

chimchar.Heal();
turtwig.Heal();

chimchar.ShowHealthBar();
turtwig.ShowHealthBar();