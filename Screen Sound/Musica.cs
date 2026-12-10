class Musica
{
    public Musica(Banda artista, string nome) // construtor com parametros de nome do artista e o nome da musica
    {
        Artista = artista;
        Nome = nome;
    }



    public string Nome { get; }
    public int Duracao { get; set; }
    public Banda Artista { get; }
    public bool Disponivel { get; set; }

    public Genero Genero { get; set; }

    public string DescricaoResumida => $"A música {Nome} pertence à banda {Artista}"; // Lambda para somente leitura (get)

    /* jeito mais longo 
        {
        get
            
            return $"A Música {nome} pertence à banda {artista}";
        {
     
    */


    public void ExibirFichaTecnica()
    {
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Artista: {Artista.Nome}");
        Console.WriteLine($"Duração: {Duracao}");
        if (Disponivel)
        {
            Console.WriteLine("Disponível no plano.");
        } else
        {
            Console.WriteLine("Adquira no plano plus.");
        }
    }
}
