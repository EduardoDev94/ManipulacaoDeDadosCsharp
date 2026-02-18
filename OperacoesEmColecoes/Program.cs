/*
Seja um aplicativo de gerenciamento de músicas onde os usuários podem organizar suas faixas
favoritas em playlists personalizadas. Para cada playlist, é essencial que o usuário tenha
controle total sobre a sequência de reprodução das músicas, permitindo reordená-las
livremente a qualquer momento. Além disso, o aplicativo precisa oferecer a funcionalidade de
reprodução aleatória para uma playlist específica, proporcionando uma experiência de audição
dinâmica e variada, sem, contudo, alterar a ordem original que o usuário definiu. O desafio
é criar uma estrutura robusta que suporte a adição e remoção eficiente de músicas, a
reordenação flexível dentro das playlists e a seleção de faixas tanto em modo sequencial
quanto aleatório.
*/

// [X] Criar as classes para musicas e playlist
// [X] Listar musicas da playlist
// [X] Adicionar musica à playlist
// [X] Obter uma musica especifica da playlist
// [X] Remover musica da playlist
// [X] Tocar uma musica aleatoria da playlist
// [X] Reordenar musicas segundo alguma logica especifica (ex. duracao)
// [X] Uma playlist nao pode ter musicas repetidas
// [] Player de musica com:
// [] - Fila de reproducao (para musicas avulsas e/ou playlists)
// [] - Historico de reproducao

using System.Collections;

Musica musica1 = new Musica("Superman", "Eminem", 193);
Musica musica2 = new Musica("Imagine", "John Lennon", 183);
Musica musica3 = new Musica("Billie Jean", "Michael Jackson", 294);
Musica musica4 = new Musica("Like a Rolling Stone", "Bob Dylan", 369);
Musica musica5 = new Musica("Bohemian Rhapsody", "Queen", 354);
Musica musica6 = new Musica("Smells Like Teen Spirit", "Nirvana", 301);

Playlist playlist1 = new Playlist { Nome = "Rock" };

playlist1.Add(musica1);
playlist1.Add(musica2);
playlist1.Add(musica3);
playlist1.Add(musica4);
playlist1.Add(musica5);
playlist1.Add(musica6);

playlist1.ObterPeloTitulo("Imagine");


PlayerDeMusica player = new PlayerDeMusica();
player.AdicionarNaFila(playlist1);
player.AdicionarNaFila(musica1);

foreach (var musica in player.Fila())
{
    Console.WriteLine($"Tocando: {musica.Titulo} - {musica.Artista}");
}

void RemoverMusicaPeloTitulo(Playlist playlist, string titulo)
{
    var musicaEncontrada = playlist.ObterPeloTitulo(titulo);
    if (musicaEncontrada is not null)
    {
        Console.WriteLine($"Removendo música...");
        playlist.Remove(musicaEncontrada);
    }
    else
    {
        Console.WriteLine($"Música não encontrada.");
    }
}

exibirPlayList(playlist1);
playlist1.ObterMusicaAleatoria();

Console.WriteLine("\nReordenando por duração...");
playlist1.OrdernarPorDuracao();
exibirPlayList(playlist1);

Console.WriteLine("\nReordenando por título...");
playlist1.OrdernarPorTitulo();
exibirPlayList(playlist1);

Console.WriteLine("\nReordenando por artista...");
playlist1.OrdernarPorArtista();
exibirPlayList(playlist1);


void exibirPlayList(Playlist playlist)
{
    Console.WriteLine($"Playlist: {playlist.Nome}");
    foreach (var musica in playlist)
    {
        Console.WriteLine($"- {musica.Titulo} - {musica.Artista} ({musica.Duracao} segundos)");
    }
}

class Musica : IComparable
{
    public string Titulo { get; set; }
    public string Artista { get; set; }
    public int Duracao { get; set; }

    public Musica(string titulo, string artista, int duracao)
    {
        Titulo = titulo;
        Artista = artista;
        Duracao = duracao;

    }
    public int CompareTo(object? obj) // iguais 0, menor: -1, maior: 1
    {
        if (obj is null) return 1;
        if (obj is Musica outraMusica) return this.Duracao.CompareTo(outraMusica.Duracao);
        return -1;

    }
}



class Playlist : ICollection<Musica>
{
    private HashSet<Musica> set = []; // Diferente da Lista, ela não permite itens duplicados
    private List<Musica> lista = [];
    public string? Nome { get; set; }

    public int Count => lista.Count;

    public bool IsReadOnly => false;

    public void Add(Musica item)
    {

        if (set.Add(item)) lista.Add(item);
        else Console.WriteLine($"A música '{item.Titulo}' já está na playlist.");
    }

    public Musica? ObterPeloTitulo(string titulo)
    {
        foreach (var musica in lista)
        {
            if (musica.Titulo.Equals(titulo)) return musica;
        }
        return null;
    }

    public Musica ObterMusicaAleatoria()
    {
        if (lista.Count == 0) Console.WriteLine("A playlist está vazia.");
        var numeroMaximo = lista.Count - 1;
        var indiceAleatorio = new Random().Next(0, numeroMaximo);
        var musicaAleatoria = lista[indiceAleatorio];
        Console.WriteLine($"Tocando música aleatória: {musicaAleatoria.Titulo} - {musicaAleatoria.Artista}");

        return lista[indiceAleatorio];
    }

    public void Clear()
    {
        lista.Clear();
    }

    public bool Contains(Musica item)
    {
        return lista.Contains(item);
    }

    public void OrdernarPorArtista()
    {
        lista.Sort(new PorArtista());
    }

    public void OrdernarPorTitulo()
    {
        lista.Sort(new PorTitulo());
    }

    public void CopyTo(Musica[] array, int arrayIndex)
    {
        lista.CopyTo(array, arrayIndex);
    }

    public IEnumerator<Musica> GetEnumerator()
    {
        return lista.GetEnumerator();
    }

    public void OrdernarPorDuracao()
    {
        lista.Sort();
    }

    public bool Remove(Musica item)
    {
        return lista.Remove(item);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

}

class PorTitulo : IComparer<Musica>
{
    public int Compare(Musica? x, Musica? y)
    {
        if (x is null && y is null) return 0;
        if (x is null) return -1;
        if (y is null) return 1;
        return x.Titulo.CompareTo(y.Titulo);
    }
}

class PorArtista : IComparer<Musica>
{
    public int Compare(Musica? x, Musica? y)
    {
        if (x is null && y is null) return 0;
        if (x is null) return -1;
        if (y is null) return 1;
        return x.Artista.CompareTo(y.Artista);
    }
}

class PlayerDeMusica
{
    private Queue<Musica> fila = [];
    private Stack<Musica> pilha = [];

    public void AdicionarNaFila(Musica musica)
    {
        fila.Enqueue(musica);
    }

    public void AdicionarNaFila(Playlist playlist)
    {
        foreach (var musica in playlist)
        {
            AdicionarNaFila(musica);
        }
    }

    public Musica? ExibirProximaMusica()
    {
        if (fila.Count == 0) return null;
        return fila.Dequeue(); 
    }


    public IEnumerable<Musica> Fila()
    {
        foreach (var musica in fila)
        {
            yield return musica;
        }
    }
}