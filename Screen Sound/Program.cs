Banda queen = new Banda("Quenn");
Album albumDoQueen = new Album("A nigth at the opera");

Musica musica1 = new Musica(queen);
musica1.Nome = "Love of my live";
musica1.Duracao = 234;

Musica musica2 = new Musica(queen);
musica2.Nome = "Bohemian Rhaspsody";
musica2.Duracao = 354;

albumDoQueen.AdicionarMusica(musica1);
albumDoQueen.AdicionarMusica(musica2);
queen.AdicionarAlbum(albumDoQueen);
queen.ExibirDiscografia();