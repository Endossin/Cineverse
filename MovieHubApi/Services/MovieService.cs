using MovieHubApi.Models;

namespace MovieHubApi.Services
{
    public class MovieService
    {
        private readonly List<Movie> _movies = new()
        {
            new Movie { Id = 1, Title = "Inception", Overview = "Um ladrão que rouba segredos corporativos através do uso da tecnologia de compartilhamento de sonhos.", PosterPath = "https://image.tmdb.org/t/p/w500/9gk7adHYeDvHkCSEqAvQNLV5Uge.jpg", BackdropPath = "https://image.tmdb.org/t/p/original/s3TBrRGB1iav7gFOCNx3H31MoES.jpg", VoteAverage = 8.8, ReleaseDate = "2010-07-16", Genres = new List<string> { "Ação", "Ficção Científica", "Aventura" }, Director = "Christopher Nolan", Cast = new List<string> { "Leonardo DiCaprio", "Joseph Gordon-Levitt", "Elliot Page" }, Runtime = 148 },
            new Movie { Id = 2, Title = "The Dark Knight", Overview = "Batman enfrenta o Coringa, um criminoso que semeia o caos em Gotham City.", PosterPath = "https://image.tmdb.org/t/p/w500/qJ2tW6WMUDux911r6m7haRef0WH.jpg", BackdropPath = "https://image.tmdb.org/t/p/original/hkBaDkMWbLaf8B1lsWsKX7Ew3Xq.jpg", VoteAverage = 9.0, ReleaseDate = "2008-07-18", Genres = new List<string> { "Ação", "Crime", "Drama" }, Director = "Christopher Nolan", Cast = new List<string> { "Christian Bale", "Heath Ledger", "Aaron Eckhart" }, Runtime = 152 },
            new Movie { Id = 3, Title = "Interstellar", Overview = "Uma equipe de exploradores viaja através de um buraco de minhoca no espaço.", PosterPath = "https://image.tmdb.org/t/p/w500/gEU2QniE6E77NI6lCU6MxlNBvIx.jpg", BackdropPath = "https://image.tmdb.org/t/p/original/xJHokMbljvjADYdit5fK5VQsXEG.jpg", VoteAverage = 8.6, ReleaseDate = "2014-11-07", Genres = new List<string> { "Aventura", "Drama", "Ficção Científica" }, Director = "Christopher Nolan", Cast = new List<string> { "Matthew McConaughey", "Anne Hathaway", "Jessica Chastain" }, Runtime = 169 },
            new Movie { Id = 4, Title = "Oppenheimer", Overview = "A história do físico J. Robert Oppenheimer e seu papel no desenvolvimento da bomba atômica.", PosterPath = "https://image.tmdb.org/t/p/w500/8Gxv8gSFCU0XGDykEGv7zR1n2ua.jpg", BackdropPath = "https://image.tmdb.org/t/p/original/rLb2cwF3Pazuxaj0sRXQ037tGI1.jpg", VoteAverage = 8.3, ReleaseDate = "2023-07-21", Genres = new List<string> { "Drama", "História" }, Director = "Christopher Nolan", Cast = new List<string> { "Cillian Murphy", "Emily Blunt", "Matt Damon" }, Runtime = 180 },
            new Movie { Id = 5, Title = "The Godfather", Overview = "O envelhecimento patriarca de uma dinastia do crime organizado transfere o controle de seu império.", PosterPath = "https://image.tmdb.org/t/p/w500/3bhkrj58Vtu7enYsLeMh8Ldgk3l.jpg", BackdropPath = "https://image.tmdb.org/t/p/original/tmU7GeKVybMWFbGe9zu1PbSFnMJ.jpg", VoteAverage = 9.2, ReleaseDate = "1972-03-24", Genres = new List<string> { "Drama", "Crime" }, Director = "Francis Ford Coppola", Cast = new List<string> { "Marlon Brando", "Al Pacino", "James Caan" }, Runtime = 175 },
            new Movie { Id = 6, Title = "Pulp Fiction", Overview = "As vidas de dois assassinos da máfia, um boxeador e um par de bandidos se entrelaçam.", PosterPath = "https://image.tmdb.org/t/p/w500/d5iIlFn5s0ImszYzBPb8JPIfbXD.jpg", BackdropPath = "https://image.tmdb.org/t/p/original/suaEOtk1N1sgg2MTM7oZd2cfVp3.jpg", VoteAverage = 8.9, ReleaseDate = "1994-10-14", Genres = new List<string> { "Thriller", "Crime" }, Director = "Quentin Tarantino", Cast = new List<string> { "John Travolta", "Uma Thurman", "Samuel L. Jackson" }, Runtime = 154 },
            new Movie { Id = 7, Title = "Avengers: Endgame", Overview = "Os Vingadores restantes se reúnem para reverter as ações de Thanos.", PosterPath = "https://image.tmdb.org/t/p/w500/or06FN3Dka5tukK1e9sl16pB3iy.jpg", BackdropPath = "https://image.tmdb.org/t/p/original/7RyHsO4yDXtBv1zUU3mTpHeQ0d5.jpg", VoteAverage = 8.4, ReleaseDate = "2019-04-26", Genres = new List<string> { "Ação", "Aventura", "Ficção Científica" }, Director = "Anthony e Joe Russo", Cast = new List<string> { "Robert Downey Jr.", "Chris Evans", "Mark Ruffalo" }, Runtime = 181 },
            new Movie { Id = 8, Title = "Parasite", Overview = "Ganância e discriminação de classe ameaçam a nova relação simbiótica entre a família rica Park e a família pobre Kim.", PosterPath = "https://image.tmdb.org/t/p/w500/7IiTTgloJzvGI1TAYymCfbfl3vT.jpg", BackdropPath = "https://image.tmdb.org/t/p/original/TU9NIjwzjoKPwQHoHshkFcQUCG.jpg", VoteAverage = 8.5, ReleaseDate = "2019-05-30", Genres = new List<string> { "Comédia", "Thriller", "Drama" }, Director = "Bong Joon-ho", Cast = new List<string> { "Song Kang-ho", "Lee Sun-kyun", "Cho Yeo-jeong" }, Runtime = 132 }
        };

        private readonly List<Serie> _series = new()
        {
            new Serie { Id = 1, Title = "Breaking Bad", Overview = "Um professor de química diagnosticado com câncer se torna fabricante de metanfetamina.", PosterPath = "https://image.tmdb.org/t/p/w500/ggFHVNu6YYI5L9pCfOacjizRGt.jpg", BackdropPath = "https://image.tmdb.org/t/p/original/tsRy63Mu5cu8etL1X7ZLyf7UP1M.jpg", VoteAverage = 9.5, FirstAirDate = "2008-01-20", Genres = new List<string> { "Drama", "Crime", "Thriller" }, NumberOfSeasons = 5, Status = "Encerrada", Cast = new List<string> { "Bryan Cranston", "Aaron Paul", "Anna Gunn" } },
            new Serie { Id = 2, Title = "Game of Thrones", Overview = "Nove famílias nobres lutam pelo controle mítico de Westeros.", PosterPath = "https://image.tmdb.org/t/p/w500/1XS1oqL89opfnbLl8WnZY1O1uJx.jpg", BackdropPath = "https://image.tmdb.org/t/p/original/2OMB0ynKlyIenMJWI2Dy9IWT4c.jpg", VoteAverage = 9.3, FirstAirDate = "2011-04-17", Genres = new List<string> { "Fantasia", "Drama", "Aventura" }, NumberOfSeasons = 8, Status = "Encerrada", Cast = new List<string> { "Emilia Clarke", "Kit Harington", "Peter Dinklage" } },
            new Serie { Id = 3, Title = "Stranger Things", Overview = "Quando um menino desaparece, sua cidade descobre um mistério envolvendo experimentos secretos.", PosterPath = "https://image.tmdb.org/t/p/w500/49WJfeN0moxb9IPfGn8AIqMGskD.jpg", BackdropPath = "https://image.tmdb.org/t/p/original/56v2KjBlU4XaOv9rVYEQypROD7P.jpg", VoteAverage = 8.7, FirstAirDate = "2016-07-15", Genres = new List<string> { "Drama", "Fantasia", "Terror" }, NumberOfSeasons = 4, Status = "Em andamento", Cast = new List<string> { "Millie Bobby Brown", "Finn Wolfhard", "Winona Ryder" } },
            new Serie { Id = 4, Title = "The Last of Us", Overview = "Joel e Ellie atravessam os EUA pós-apocalíptico infectado por um fungo.", PosterPath = "https://image.tmdb.org/t/p/w500/uKvVjHNqB5VmOrdxqAt2F7J78ED.jpg", BackdropPath = "https://image.tmdb.org/t/p/original/uDgy6hyPd7FdAZrPIgchgaKSPAj.jpg", VoteAverage = 8.8, FirstAirDate = "2023-01-15", Genres = new List<string> { "Drama", "Ação", "Ficção Científica" }, NumberOfSeasons = 2, Status = "Em andamento", Cast = new List<string> { "Pedro Pascal", "Bella Ramsey", "Gabriel Luna" } },
            new Serie { Id = 5, Title = "The Office", Overview = "Um mockumentary sobre os funcionários de uma empresa de papel em Scranton.", PosterPath = "https://image.tmdb.org/t/p/w500/qWnJzyZhyy74gjpSjIXWmuk0ifX.jpg", BackdropPath = "https://image.tmdb.org/t/p/original/mH8QSuQRsF1q5Cu2OEstoQNXYFO.jpg", VoteAverage = 8.9, FirstAirDate = "2005-03-24", Genres = new List<string> { "Comédia" }, NumberOfSeasons = 9, Status = "Encerrada", Cast = new List<string> { "Steve Carell", "John Krasinski", "Jenna Fischer" } },
            new Serie { Id = 6, Title = "Dark", Overview = "Uma saga de viagem no tempo que conecta quatro famílias na cidade alemã de Winden.", PosterPath = "https://image.tmdb.org/t/p/w500/apbrbWs8M9lyOpJYU5WXrpFbk1Z.jpg", BackdropPath = "https://image.tmdb.org/t/p/original/rrGnSWyBKkqkzX3cFMNsGjEhHUH.jpg", VoteAverage = 8.8, FirstAirDate = "2017-12-01", Genres = new List<string> { "Ficção Científica", "Thriller", "Drama" }, NumberOfSeasons = 3, Status = "Encerrada", Cast = new List<string> { "Louis Hofmann", "Oliver Masucci", "Karoline Eichhorn" } },
            new Serie { Id = 7, Title = "Chernobyl", Overview = "A história verdadeira do acidente nuclear de 1986 e da investigação que se seguiu.", PosterPath = "https://image.tmdb.org/t/p/w500/hlLXt2tOPT6RRnjiUmoxyG1LTFi.jpg", BackdropPath = "https://image.tmdb.org/t/p/original/ydlY3iPfeOAvu8gVqrxPoMvzNCn.jpg", VoteAverage = 9.4, FirstAirDate = "2019-05-06", Genres = new List<string> { "Drama", "História", "Thriller" }, NumberOfSeasons = 1, Status = "Encerrada", Cast = new List<string> { "Jared Harris", "Stellan Skarsgård", "Emily Watson" } },
            new Serie { Id = 8, Title = "Wednesday", Overview = "Wednesday Addams estuda na Academia Nevermore enquanto tenta controlar seus poderes psíquicos.", PosterPath = "https://image.tmdb.org/t/p/w500/9PFonBhy4cQy7Jz20NpMygczOkv.jpg", BackdropPath = "https://image.tmdb.org/t/p/original/iHSwvRVsRyxpX7FE7GbviaDvgGZ.jpg", VoteAverage = 8.2, FirstAirDate = "2022-11-23", Genres = new List<string> { "Comédia", "Fantasia", "Terror" }, NumberOfSeasons = 2, Status = "Em andamento", Cast = new List<string> { "Jenna Ortega", "Gwendoline Christie", "Riki Lindhome" } }
        };

        public List<Movie> GetAllMovies() => _movies;

        public List<Serie> GetAllSeries() => _series;

        public Movie? GetMovieById(int id) =>
            _movies.FirstOrDefault(m => m.Id == id);

        public Serie? GetSerieById(int id) =>
            _series.FirstOrDefault(s => s.Id == id);

        public List<Movie> SearchMovies(string query) =>
            _movies.Where(m =>
                m.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                m.Overview.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                m.Genres.Any(g => g.Contains(query, StringComparison.OrdinalIgnoreCase))
            ).ToList();

        public List<Serie> SearchSeries(string query) =>
            _series.Where(s =>
                s.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                s.Overview.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                s.Genres.Any(g => g.Contains(query, StringComparison.OrdinalIgnoreCase))
            ).ToList();

        public List<Movie> GetTopRatedMovies() =>
            _movies.OrderByDescending(m => m.VoteAverage).Take(5).ToList();

        public List<Serie> GetTopRatedSeries() =>
            _series.OrderByDescending(s => s.VoteAverage).Take(5).ToList();
    }
}