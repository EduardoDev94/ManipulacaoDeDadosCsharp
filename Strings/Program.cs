using var arquivo = new FileStream("musicas.csv", FileMode.Open, FileAccess.Read);
using var stream = new StreamReader(arquivo);


var artista1 = "Eminem";
var artista2 = "Eminem";

Console.WriteLine(artista1 == artista2);
Console.WriteLine(ReferenceEquals(artista1, artista2));

void ComparandoStrings ()
{
    var musica = ObterMusicas(stream)
    .Where(musica => musica.Artista.Equals("COLDPLAY", StringComparison.OrdinalIgnoreCase))
    .Take(20);


    // métodos que utilizam StringComparison
    "Coldplay".Equals("coldplay", StringComparison.OrdinalIgnoreCase);
    "Coldplay".StartsWith("cold", StringComparison.OrdinalIgnoreCase);
    "Coldplay".EndsWith("coldplay", StringComparison.OrdinalIgnoreCase);
    "Coldplay".IndexOf("coldplay", StringComparison.OrdinalIgnoreCase);
    "Coldplay".Contains("OLD", StringComparison.OrdinalIgnoreCase);
    "Coldplay".Replace("cold", "warm", StringComparison.OrdinalIgnoreCase);

}



void ExibirMusicaEmTabela(IEnumerable<Musica> musicas)
{
    var colunaTitulo = "Título".PadRight(30);
    var colunaArtista = "Artista".PadRight(20);
    var colunhaDuracao = "Duração".PadRight(10);
    var colunaLancamento = "Lançamento".PadRight(15);

    Console.WriteLine($"{colunaTitulo} | {colunaArtista} | {colunhaDuracao} | {colunaLancamento}");
    var borda =  "".PadRight(100, '=');
    Console.WriteLine (borda);


    Console.WriteLine("\nMúsicas do arquivo:");
    foreach (var musica in musicas)
    {
        foreach (var genero in musica.Generos)
        {
            Console.WriteLine($"Gênero: {genero}");
        }
        var linha = $"\t- {musica.Titulo, -30} {musica.Artista, -20} - {musica.Duracao, -10:F2}  {musica.Lancamento, -15:dd/MM/yyyy}";
        Console.WriteLine(linha);
    }
}

void alterandoNomeDaMusica(Musica musica)// imutabilidade de strings
{
    if (musica is not null)
    {
        Console.WriteLine($"Música encontrada: {musica.Titulo} - {musica.Artista}");

        musica.Titulo = musica.Titulo.Replace("The ", "");

        Console.WriteLine($"Título atualizado: {musica.Titulo}");
    }
    else
    {
        Console.WriteLine("Nenhuma música encontrada com o título começando com 'T'.");
    }
}



//ExibirMusicas(musicas);

void ValidandoSenha()
{

    //string = [] de caracteres, isto é possível utilizar métodos Link
    var senha = "123Macadamia@ff";
    /* 
    Regras para ter uma senha forte:
    No mínimo 8 caracteres
    No mínimo 1 letra maiúscula
    No mínimo 1 letra minúscula
    No mínimo 1 número
    Um caractere especial
 */
    var totalDeCaracteres = senha.Length;// ou senha.Count();
    var totalLetrasMaisculas = senha.Count(c => char.IsUpper(c));
    var totalLetrasMinusculas = senha.Count(c => char.IsLower(c));
    var totalNumeros = senha.Count(c => char.IsDigit(c));
    var totalCaracteresEspeciais = senha.Count(c => !char.IsLetterOrDigit(c));

    if (totalDeCaracteres < 8
        || totalLetrasMaisculas == 0
        || totalLetrasMinusculas == 0
        || totalNumeros == 0
        || totalCaracteresEspeciais == 0)
    {
        Console.WriteLine("Senha fraca");
    }
    else
    {
        Console.WriteLine("Senha forte");
    }
}

void ExibirMusicas(IEnumerable<Musica> musicas)
{
    Console.WriteLine("\nMúsicas do arquivo:");
    foreach (var musica in musicas)
    {
        foreach (var genero in musica.Generos)
        {
            Console.WriteLine($"Gênero: {genero}");
        }
        var linha = $"\t- {musica.Titulo} ({musica.Artista}) - {musica.Duracao}s  [{musica.Lancamento}]";
        Console.WriteLine(linha);
    }
}

IEnumerable<Musica> ObterMusicas(StreamReader stream)
{
    var linha = stream.ReadLine();
    while (linha is not null)
    {
        var partes = linha.Split(';');
        var musica = new Musica
        {
            Titulo = partes[0],
            Artista = partes[1],
            Duracao = Convert.ToInt32(partes[2]),
            Generos = partes[3].Split(',', StringSplitOptions.TrimEntries),
            Lancamento = Convert.ToDateTime(partes[4])
        };
        yield return musica;
        linha = stream.ReadLine();
    }
}

class Musica
{
    public string Titulo { get; set; }
    public string Artista { get; set; }
    public int Duracao { get; set; }
    public IEnumerable<string> Generos { get; set; }
    public DateTime Lancamento { get; set; }
}