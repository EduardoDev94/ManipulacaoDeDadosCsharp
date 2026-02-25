/*
    Seja um arquivo com músicas em formato CSV (Comma Separated Values). 

    Implemente as funções abaixo:
    //     [x] Leia-o como uma coleção de músicas
    //     [x] Filtre a coleção por artista (por ex. Coldplay, Metallica, AC/DC)
    //     [x] Filtre a coleção por gênero (por ex. rock)
    //     [x] Filtre a coleção por duração (por ex. maiores que 5 minutos)
    //     [x] Ordene a coleção por artista
    //     [x] Ordene a coleção por artista e em seguida por músicas com duração crescente
    //     [x] Crie uma coleção de artistas e suas músicas
    //     [x] Informe a duração média das músicas da coleção
    //     [x] Informe a duração total das músicas da coleção
    //     [x] Informe qual artista tem mais músicas na coleção
    //     [x] Informe a música com maior duração da coleção
    //     [x] Informe a música com menor duração da coleção
    //     [x] Informe quantas músicas existem na coleção
    //     [x] Informe quantas músicas existem na coleção com mais de 10 minutos de duração
    //     [x] Informe quanto tempo levaria para ouvir toda a coleção
           [x] Informe os gêneros musicais presentes na coleção
           [x] Artista com pelo menos uma música com duração maior que 8 minutos (480 segundos)
           [x] Artista com pelo meno uma musica de Reggae

*/

/*
Fluxo Padrão: Estágio 1 (Origem Dados) > Estágio 2 > ... > Estágio N

LINQ - Categorias de operações para manipulação de coleções
============================================================

Filtro (+)      | coleção c/ tam menor/igual atendendo condição | Where, Distinct
Projeção (+)    | coleção transformada, do mesmo tipo ou não    | Select, SelectMany
Ordenação (+)   | coleção ordenada pela expressão lambda        | OrderBy, ThenBy
Agregação (*)   | valor único a partir de operação de acúmulo   | Sum, Min, Max
Agrupamento (+) | coleção de grupos onde a chave é o argumento  | GroupBy
Elementos (*)   | elemento único T a partir do argumento        | First, Last, MinBy
Existência (*)  | booleano a partir da operação e argumento     | All, Any, Contains
Conversão (*)   | coleção em outra estrutura                    | ToList, ToArray

+ operações avalidas sob demanda (yield)
* operações avalidas imediatamente
*/



using var arquivo = new FileStream("musicas.csv", FileMode.Open, FileAccess.Read);
using var stream = new StreamReader(arquivo);
OperacoesDeVereficacaoDeExistencia(stream);

//OperacoesDeObtencaoDeElementos(stream);

void OperacoesDeVereficacaoDeExistencia(StreamReader stream)
{
    var musicas = ObterMusica(stream).ToList();
    var artistas = musicas
        .GroupBy(m => m.Artista)
        .Where(g => g.Any(m => m.Duracao > 500));
    foreach (var artist in artistas)
    {
        Console.WriteLine($"Artista: {artist.Key} | Quantidade de músicas: {artist.Count()}");

    }


    var reggae = musicas
        .GroupBy(m => m.Artista)
        .Where(g => g.Any(m => m.Generos.Contains("Reggae")));
    foreach (var artist in reggae)
    {
        Console.WriteLine($"{artist.Key}");
    }
}


void OperacoesDeAgrupamento2(StreamReader stream)
{
    var artistas = ObterMusica(stream)
    .GroupBy(m => m.Artista)
    .Select(g => new
    {
        Artista = g.Key,
        Musicas = g.ToList(),
        Total = g.Count()
    })
    .MaxBy(a => a.Total);
    if (artistas is not null)
        Console.WriteLine($"O artista com maior quantidade de músicas é: {artistas.Artista} com {artistas.Total} musicas");
}
void OperacoesDeObtencaoDeElementos(StreamReader stream)
{
    var musicas = ObterMusica(stream).ToList();
    var primeiraMusica = musicas.First();
    Console.WriteLine($"Primeira música: {primeiraMusica.Titulo} - {primeiraMusica.Artista} - {primeiraMusica.Duracao} segundos");

    var musicaComMaiorDuracao = musicas.MaxBy(m => m.Duracao);
    Console.WriteLine($"A musica com maior duração é: {musicaComMaiorDuracao.Titulo} com {musicaComMaiorDuracao.Duracao} segundos");
}



void OperacoesDeAgrupamento(StreamReader stream)
{
    var artistas = ObterMusica(stream)
    .GroupBy(m => m.Artista);

    foreach (var artista in artistas.Take(10))
    {
        Console.WriteLine($"Artista: {artista.Key} | Quantidade de músicas: {artista.Count()}");
        foreach (var musica in artista)
        {
            Console.WriteLine($"  - {musica.Titulo} ({musica.Duracao} segundos)");
        }

    }
}

void EstatisticasDeMusicas(StreamReader stream)
{
    var musicas = ObterMusica(stream).ToList();

    Console.WriteLine($"\nExistem {musicas.Count()} músicas na coleção.");
    Console.WriteLine($"\nExistem {musicas.Count(m => m.Duracao >= 600)} músicas com mais do que 10 minutos na coleção.");
    Console.WriteLine($"\nA música com menor duração da coleção leva {musicas.Min(m => m.Duracao)} segundos.");
    Console.WriteLine($"\nA música com maior duração da coleção leva {musicas.Max(m => m.Duracao)} segundos.");
    Console.WriteLine($"\nA duração média das músicas da coleção é {musicas.Average(m => m.Duracao)} segundos.");
    Console.WriteLine($"\nVocê vai levar {musicas.Sum(m => m.Duracao) / (3600 * 24)} dias para ouvir toda a coleção!");
}

void OperacoesDeProjecao2(StreamReader stream)
{
    var generos = ObterMusica(stream)
    .SelectMany(m => m.Generos)
    .Distinct()
    .OrderBy(g => g);
    foreach (var m in generos)
    {
        Console.WriteLine(m);
    }
}

void OperacoesDeProjecao(StreamReader stream)
{

    var artistas = ObterMusica(stream)
    .Select(m => m.Artista) // Projeção/transformação dos dados
    .Distinct()
    .OrderBy(a => a);

    foreach (var artista in artistas)
    {
        Console.WriteLine($"{artista}");
    }
}

void OperacoesDeFiltroEOrdenacao(StreamReader stream)
{
    var musicasFiltradas = ObterMusica(stream) // 1º passo: Obter os dados
    .Where(m => m.Artista.Equals("Eminem")) // 2º passo: Filtrar os dados
    .Where(m => m.Duracao >= 100) // 2º passo: Filtrar os dados
    .OrderBy(m => m.Titulo)  // 3º passo: Ordenar os dados 
    .ThenBy(m => m.Duracao); // 3º passo: Ordenar os dados
    ExibirMusica(musicasFiltradas);
    //   .Take(10);// 4º passo: Limitar a quantidade de dados exibidos
    //   .Skip(15); // 4º passo: Pular os primeiros dados e exibir o restante 

    //Skip e take são métodos para paginação de dados.
}

void ExibirMusica(IEnumerable<Musica> musicas)
{
    var contador = 0;
    Console.WriteLine("Exibindo as músicas: ");
    foreach (var musica in musicas)
    {
        Console.WriteLine($"Título: {musica.Titulo} | Artista: {musica.Artista} | Duração: {musica.Duracao}");
        contador++;
        // if (contador == 10) break;
    }

}



IEnumerable<Musica> ObterMusica(StreamReader stream)
{
    var linha = stream.ReadLine();
    while (linha is not null)
    {
        var partes = linha.Split(';');

        var musica = new Musica(
            partes[0],
            partes[1],
            Convert.ToInt32(partes[2]),
            partes[3].Split(',').Select(g => g.Trim())
        );
        yield return musica;
        linha = stream.ReadLine();
    }
}


public class Musica
{
    public Musica(string titulo, string artista, int duracao, IEnumerable<string> generos)
    {
        Titulo = titulo;
        Artista = artista;
        Duracao = duracao;
        Generos = generos;
    }

    public string Titulo { get; set; }
    public string Artista { get; set; }
    public int Duracao { get; set; }
    public IEnumerable<string> Generos { get; set; }

}