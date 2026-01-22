using System.Diagnostics.CodeAnalysis;
using System.Dynamic;

namespace film
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> filmid = GetMovies();
            Console.WriteLine("Milline on sinu lemmikfilm?");
            string lemmikFilm = ReadAnswer();
            DoesMovieExist(filmid, lemmikFilm);
            filmid = DoYouLikeThisMovie(filmid, "Tron 1983");

            List<string> otsitavadFilmid = new List<string> { "Terminator", "Vanamehe Film", "Kratt" };
            IdentifyMovies(filmid, otsitavadFilmid);
        }
    }

        public static void IdentifyMovies(List<string> collection, List<string> filter)
        {



            string messages = "";
            foreach (var movie in collection)
            {
                int itemnr = 0;
                foreach (var filterItem in filter)
                {
                    if (itemnr == 0)
                    {
                        messages += "I'll be back.\n";
                    }
                    else if (itemnr == 1)
                    {
                        messages += 
                    }
                }
            }
        }





    public static List<string> DoYouLikeThisMovie(List<string>)
}
