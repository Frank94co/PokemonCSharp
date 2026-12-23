using PokemonManager.Models;
using PokemonManager.Models.Species;
using PokemonManager.Items;
using PokemonManager.Services;

Console.WriteLine("=== POKÉMON MANAGER V3 ===");

Pokemon charmander = new Charmander("Blaze");
Pokemon squirtle = new Squirtle("Aqua");
Pokemon bulbasaur = new Bulbasaur("Forest");

Pokemon[] team =
{
    charmander,
    squirtle,
    bulbasaur
};

Console.WriteLine("\n--- EQUIPO ---");

foreach (Pokemon pokemon in team)
{
    Console.WriteLine(
        $"{pokemon.Name} ({pokemon.Species})");

    Console.WriteLine(
        $"Movimiento: " +
        pokemon.GetSpecialAttack().Name);

    pokemon.ShowHealthBar();
}

Console.WriteLine("\n--- PRUEBA DE HABILIDAD ---");

charmander.TakeDamage(26);

Console.WriteLine($"PS: {charmander.CurrentHealth}");

Console.WriteLine(
    $"Multiplicador: " +
    charmander.GetAttackMultiplier());

charmander.Heal();

Console.WriteLine("\n--- PRUEBA DE OBJETO ---");

squirtle.EquipItem(new OranBerry());

squirtle.TakeDamage(30);

Console.WriteLine($"PS: {squirtle.CurrentHealth}");

Console.WriteLine(
    $"Objeto: " +
    (squirtle.HeldItem?.Name ?? "Ninguno"));

squirtle.Heal();

Console.WriteLine("\n--- COMBATE ---");

BattleService battleService = new();

var winner = battleService.RunBattle(charmander, bulbasaur, new AdaptiveStrategy(), new AdaptiveStrategy());

Console.WriteLine($"Vencedor: {winner.Name}");