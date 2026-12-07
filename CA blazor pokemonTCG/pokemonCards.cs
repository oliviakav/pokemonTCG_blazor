namespace CA_blazor_pokemonTCG; 

public class PokemonCardSummary
{
    public string Id { get; set; } = string.Empty;
    public string LocalId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Image { get; set; }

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

public class PokemonSeriesSummary
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class PokemonSeriesDetail : PokemonSeriesSummary
{
    public List<SeriesSetSummary> Sets { get; set; } = new();
}

public class SeriesSetSummary
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}
