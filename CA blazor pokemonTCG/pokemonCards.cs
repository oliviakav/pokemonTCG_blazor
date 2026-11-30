namespace CA_blazor_pokemonTCG; // Make sure this matches your project name!

public class PokemonCardSummary
{
    public string Id { get; set; } = string.Empty;
    public string LocalId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Image { get; set; }

    // TCGdex requires appending quality + file extension to the base image URL
    public string HighResImageUrl => string.IsNullOrEmpty(Image)
        ? "https://placeholder.com"
        : $"{Image}/high.webp";
}

public class PokemonCardDetail : PokemonCardSummary
{
    public string? Category { get; set; }
    public int? Hp { get; set; }
    public string? Rarity { get; set; }
    public string? Illustrator { get; set; }
    public List<string>? Types { get; set; }
    public List<int>? DexId { get; set; }
    public CardSet? Set { get; set; }
    public List<CardAttack>? Attacks { get; set; }
}

public class CardSet
{
    public string Name { get; set; } = string.Empty;
}

public class CardAttack
{
    public string Name { get; set; } = string.Empty;
    public object? Damage { get; set; }
    public string? Effect { get; set; }
}