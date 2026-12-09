class Musica
{
    public string Nome { get; set; }
    public int Duracao { get; set; }
    public string Artista { get; set; }
    public bool Disponivel { get; set; }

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
        Console.WriteLine($"Artista: {Artista}");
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