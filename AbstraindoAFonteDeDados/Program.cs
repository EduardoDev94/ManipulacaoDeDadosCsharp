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
 
*/

using var arquivo = new FileStream("musicas.csv", FileMode.Open, FileAccess.Read);
using var stream = new StreamReader(arquivo);

var musicasFiltradas = ObterMusica(stream) // 1º passo: Obter os dados
    .FiltrarPor( m => m.Artista == "Eminem")// 2º passo: Filtrar os dados
    .FiltrarPor(m => m.Duracao >= 400); // 2º passo: Filtrar os dados



//var musicasFiltradasPorArtista = FiltrarPorArtista(musicas, "Coldplay");
ExibirMusica(musicasFiltradas);
void ExibirMusica(IEnumerable<Musica> musicas)
{
    var contador = 0;
    Console.WriteLine("Exibindo as músicas: ");
    foreach(var musica in musicas)
    {
        Console.WriteLine($"Título: {musica.Titulo} | Artista: {musica.Artista} | Duração: {musica.Duracao}");
        contador++;
       // if (contador == 10) break;
    }
    
}



IEnumerable<Musica> ObterMusica(StreamReader stream)
{
    var linha = stream.ReadLine();
    while(linha is not null)
    {
        var partes = linha.Split(';');

        var musica = new Musica(
            partes[0],
            partes[1],
            Convert.ToInt32(partes[2])
        );
        yield return musica;
        linha = stream.ReadLine();
    }
}


bool FiltrarPorArtista (Musica musica) => musica.Artista == "Eminem";
bool FiltrarMaisLongasQue(Musica musica) => musica.Duracao >= 400;
bool FiltrarPorTituloComecandoComA(Musica musica) => musica.Titulo.StartsWith("A");

// Func<Musica, bool> condicao = FiltrarPorArtista; // delegate, tipos que representam métodos com mesma assinatura.

static class MusicaExtensions // métodos de extensão para a classe Musica
{
    public static IEnumerable<Musica> FiltrarPor(this IEnumerable<Musica> musicas, Func<Musica,bool> condicao)
    {
        foreach (var musica in musicas)
        {
            if (condicao(musica)) yield return musica;

        }
    }

    //public static IEnumerable<Musica> FiltrarMaisLongasQue(this IEnumerable<Musica> musicas, int duracao)
    //{
    //    foreach (var musica in musicas)
    //    {
    //        
    //        if (musica.Duracao >= duracao) yield return musica;

    //    }
    //}
}   

public class Musica
{
    public Musica(string titulo, string artista, int duracao)
    {
        Titulo = titulo;
        Artista = artista;
        Duracao = duracao;
    }

    public string Titulo { get; set; }
    public string Artista { get; set; }
    public int Duracao { get; set; }

}