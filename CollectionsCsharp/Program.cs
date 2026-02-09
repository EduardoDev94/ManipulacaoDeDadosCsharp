
using System.Collections;
using System.ComponentModel;

var carrinho = new List<Produto>()
{
    new Produto("Camisa", 29.90),
    new Produto("Calça", 99.90),
    new Produto("Tênis", 199.90)
};

var diaSemana = new DiaDasSemanas();

foreach (string dia in diaSemana)
{
    Console.WriteLine(dia);
}

void PercorrendoComEnumerator() //foreach com enumerator
{
    var enumerator = diaSemana.GetEnumerator();
    while (enumerator.MoveNext())
    {
        var dia = enumerator.Current;
        Console.WriteLine(dia);
    }
}

var contador = 0;
var listaDePares = NumerosParesComYield(1000);
foreach (var numero in listaDePares)
{
    contador++;
    Console.WriteLine(numero);
    if (contador > 7) break;
}

IEnumerable<int> NumerosParesSemYield(int limite)
{
    var lista = new List<int>();
    for (int i = 0; i < limite; i++)
    {
        Console.WriteLine($"Processando elemento {i}");
        lista.Add(i * 2);
    }
    return lista;
}

IEnumerable<int> NumerosParesComYield(int limite)
{

    for (int i = 0; i < limite; i++)
    {
        Console.WriteLine($"Processando elemento {i}");
        yield return i * 2;
    }

}

void PercorrendoComFor()
{
    for (int i = 0; i < carrinho.Count; i++)
    {
        var produto = carrinho[i];

        Console.WriteLine(produto.Nome);
    }
}

void PercorrendoComForeach()
{
    foreach (var produto in carrinho)
    {
        Console.WriteLine(produto.Nome);
    }
}

class Produto
{
    public string Nome { get; set; }
    public double Preco { get; set; }
    public Produto(string nome, double preco)
    {
        Nome = nome;
        Preco = preco;
    }
}

//class DiaDasSemanasEnumerator : IEnumerator<string>
//{

//    private int position = -1;

//    private string[] Dias = new string[]
//    {
//        "Domingo",
//        "Segunda-feira",
//        "Terça-feira",
//        "Quarta-feira",
//        "Quinta-feira",
//        "Sexta-feira",
//        "Sábado"
//    };
//    private int count = 0;

//    public string Current => Dias[position];
//    object IEnumerator.Current => Current;

//    public void Dispose()
//    {

//    }

//    public bool MoveNext()
//    {
//        position++;
//        return position < Dias.Length;
//    }

//    public void Reset()
//    {
//        position = -1;
//    }
//}

class DiaDasSemanas : IEnumerable<string>

{

    public IEnumerator<string> GetEnumerator()
    {

        yield return "Domingo";
        yield return "Segunda-feira";
        yield return "Terça-feira";
        yield return "Quarta-feira";
        yield return "Quinta-feira";
        yield return "Sexta-feira";
        yield return "Sábado";
    
       // return new DiaDasSemanasEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
