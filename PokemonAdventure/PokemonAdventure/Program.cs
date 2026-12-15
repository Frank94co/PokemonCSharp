Console.WriteLine("=== POKÉMON BATTLE ENGINE ===");

var pokemon1 = ReadPokemon("Primer Pokémon");
var pokemon2 = ReadPokemon("Segundo Pokémon");

int wins1 = 0;
int wins2 = 0;
string? answer;

do {

    int winner = RunBattle(pokemon1, pokemon2);
    if(winner == 1)
        wins1++;
    else
        wins2++;

    Console.WriteLine($"{pokemon1.Name} {wins1} - {wins2} {pokemon2.Name}");

    Console.Write("¿Revancha? (s/n): ");
    answer = Console.ReadLine()?.Trim();
}while(string.Equals(answer, "s", StringComparison.OrdinalIgnoreCase));

if (wins1 == wins2)
{
    Console.WriteLine("La sesión termina en empate.");
}
else
{
    Console.WriteLine($"Vencedor: {(wins1 > wins2 ? pokemon1.Name : pokemon2.Name)}");
}



static int RunBattle((string Name, string Type, int Level, int Health, int Attack, int Defense) pokemon1, (string Name, string Type, int Level, int Health, int Attack, int Defense) pokemon2)
{
    int rounds = 0;
    int attacks = 0;
    int criticalHits = 0;
    int health1 = pokemon1.Health;
    int health2 = pokemon2.Health;
    while (health1 > 0 && health2 > 0)
    {
        rounds++;

        Console.WriteLine($"\n=== RONDA {rounds} ===");

        var result1 = ExecuteTurn(pokemon1.Name, pokemon1.Type, pokemon1.Level, pokemon1.Attack,
                                  pokemon2.Name, pokemon2.Type, pokemon2.Defense, health2);

        health2 = result1.RemainingHealth;
        attacks++;

        if (result1.IsCritical)
            criticalHits++;

        ShowHealthBar(pokemon2.Name, health2, pokemon2.Health);

        if (health2 == 0)
            break;

        var result2 = ExecuteTurn(pokemon2.Name, pokemon2.Type, pokemon2.Level, pokemon2.Attack,
                                  pokemon1.Name, pokemon1.Type, pokemon1.Defense, health1);

        health1 = result2.RemainingHealth;
        attacks++;

        if (result2.IsCritical)
            criticalHits++;

        ShowHealthBar(pokemon1.Name, health1, pokemon1.Health);
    }

    string winner = health1 > 0 ? pokemon1.Name : pokemon2.Name;

    int winnerHealth = health1 > 0 ? health1 : health2;

    Console.WriteLine("\n=== RESULTADO ===");
    Console.WriteLine($"Ganador: {winner}");
    Console.WriteLine($"Rondas: {rounds}");
    Console.WriteLine($"Ataques: {attacks}");
    Console.WriteLine($"Críticos: {criticalHits}");
    Console.WriteLine($"PS restantes: {winnerHealth}");

    return health1 > 0 ? 1 : 2;
}

static string ReadName(string message)
{
    while (true)
    {
        Console.Write(message);
        string? name = Console.ReadLine()?.Trim();

        if (name is null)
            throw new EndOfStreamException();

        if (!string.IsNullOrWhiteSpace(name))
            return name;

        Console.WriteLine("Nombre inválido.");
    }
}

static string ReadType(string message)
{
    List<string> validTypes = new List<string> { "Fuego", "Agua", "Planta" };

    while (true)
    {
        Console.Write(message);
        string? type = Console.ReadLine()?.Trim();

        if (type is null)
            throw new EndOfStreamException();

        foreach (string validType in validTypes)
        {
            if (string.Equals(type, validType, StringComparison.OrdinalIgnoreCase))
            {
                return validType;
            }
        }

        Console.WriteLine("Solo se admiten los tipos Fuego, Agua y Planta.");
    }
}

static int ReadInteger(string message, int min, int max)
{
    int value;

    do
    {
        Console.Write(message);
        string? input = Console.ReadLine();

        if (input is null)
            throw new EndOfStreamException();

        if (int.TryParse(input, out value) && value >= min && value <= max)
        {
            return value;
        }

        Console.WriteLine( $"Introduce un entero entre {min} y {max}.");

    } while (true);
}

static (string Name, string Type, int Level, int Health, int Attack, int Defense) ReadPokemon(string title)
{
    Console.WriteLine($"\n--- {title} ---");

    string name = ReadName("Nombre: ");
    string type = ReadType("Tipo: ");

    int level = ReadInteger("Nivel: ", 1, 100);
    int health = ReadInteger("PS: ", 1, 999);
    int attack = ReadInteger("Ataque: ", 1, 255);
    int defense = ReadInteger("Defensa: ", 1, 255);

    return (name, type, level, health, attack, defense);
}

static double GetEffectiveness( string attackerType, string defenderType)
{
    return (attackerType, defenderType) switch
    {
        ("Fuego", "Planta") => 2.0,
        ("Agua", "Fuego") => 2.0,
        ("Planta", "Agua") => 2.0,
        _ => 0.5
    };
}

static (int Damage, bool IsCritical) CalculateDamage(int level, int attack, int defense, double effectiveness)
{
    const int CriticalChance = 10;
    const double CriticalMultiplier = 1.5;

    double baseDamage = (double)level * attack / defense;

    bool isCritical = Random.Shared.Next(100) < CriticalChance;

    double multiplier = isCritical ? CriticalMultiplier : 1.0;

    int damage = Math.Max(1, (int)Math.Floor( baseDamage * effectiveness * multiplier ));

    return (damage, isCritical);
}

static (int RemainingHealth, bool IsCritical) ExecuteTurn(
    string attackerName,
    string attackerType,
    int attackerLevel,
    int attackerAttack,
    string defenderName,
    string defenderType,
    int defenderDefense,
    int defenderHealth)
{
    double effectiveness = GetEffectiveness(attackerType, defenderType);

    var result = CalculateDamage(attackerLevel, attackerAttack, defenderDefense, effectiveness);

    Console.WriteLine($"{attackerName} ataca a {defenderName}.");

    if (result.IsCritical)
        Console.WriteLine("¡Golpe crítico!");

    if (effectiveness > 1)
        Console.WriteLine("¡Es supereficaz!");
    else if (effectiveness < 1)
        Console.WriteLine("No es muy eficaz...");

    int remainingHealth = Math.Max(0, defenderHealth - result.Damage);

    Console.WriteLine($"Daño: {result.Damage}");

    if (remainingHealth == 0)
        Console.WriteLine($"¡{defenderName} se ha debilitado!");

    return (remainingHealth, result.IsCritical);
}

static void ShowHealthBar(string name, int currentHealth, int maxHealth)
{
    const int BarLength = 20;

    int filled = (int)(
        (double)currentHealth / maxHealth * BarLength
    );

    Console.Write($"{name}: [");

    for (int i = 0; i < BarLength; i++)
    {
        Console.Write(i < filled ? '█' : '░');
    }

    Console.WriteLine($"] {currentHealth}/{maxHealth} PS");
}