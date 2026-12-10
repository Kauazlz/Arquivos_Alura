
Banda queen = new Banda("Quenn");
Album albumDoQueen = new Album("A nigth at the opera");

Musica musica1 = new Musica(queen, "Love of my live")
{
    Duracao = 213,
    Disponivel = true,
};

Musica musica2 = new Musica(queen, "Bohemian Rhaspsody")
{
    Duracao = 354,
    Disponivel = false,
};

albumDoQueen.AdicionarMusica(musica1);
albumDoQueen.AdicionarMusica(musica2);
queen.AdicionarAlbum(albumDoQueen);

musica1.ExibirFichaTecnica();
musica2.ExibirFichaTecnica();

queen.ExibirDiscografia();