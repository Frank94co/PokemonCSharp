using PokemonManager.Models;
using PokemonManager.Services;

Console.WriteLine("=== POKÉMON MANAGER V2 ===");

Pokemon treecko = new("Treecko", PokemonType.Grass);

treecko.ShowInfo();

Console.WriteLine("\n--- Prueba de daño ---");

treecko.TakeDamage(15);
treecko.ShowHealthBar();

treecko.Heal(100);
treecko.ShowHealthBar();

Console.WriteLine("\n--- Prueba de experiencia ---");

treecko.GainExperience(1800);
treecko.ShowInfo();

Console.WriteLine("\n--- Prueba de nombre ---");

treecko.Rename("Forest");
Console.WriteLine(treecko.Name);

Console.WriteLine("\n--- Prueba de validación ---");

try
{
    treecko.TakeDamage(-20);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine(
        $"Operación rechazada: {ex.Message}");
}

Console.WriteLine("\n--- Combate ---");

Pokemon chimchar = new(
    "Chimchar",
    PokemonType.Fire,
    8, 35, 16, 16, false);

BattleService service = new();

Pokemon winner = service.RunBattle(chimchar, treecko);

winner.ShowInfo();