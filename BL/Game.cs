using System.Diagnostics.Eventing.Reader;
using System.Linq.Expressions;
using System.Reflection.PortableExecutable;

namespace FirstHomeworkGame.BL
{
    public class Game
    {
        public int id;
        public string name;
        public string steamUrl;
        public string image;
        public string releaseDate;
        public string reviewSummary;
        public double price;
        public List<string> tags;
        public bool windows;
        public bool mac;
        public bool linux;

        public static List<Game> GamesList = new List<Game>();



        public Game(int id, string name, string steamUrl, string image, string releaseDate, string reviewSummary, double price, List<string> tags, bool windows, bool mac, bool linux)
        {
            this.id = id;
            this.name = name;
            this.steamUrl = steamUrl;
            this.image = image;
            this.releaseDate = releaseDate;
            this.reviewSummary = reviewSummary;
            this.price = price;
            this.tags = tags;
            this.windows = windows;
            this.mac = mac;
            this.linux = linux;
        }



        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string SteamUrl { get => steamUrl; set => steamUrl = value; }
        public string Image { get => image; set => image = value; }
        public string ReleaseDate { get => releaseDate; set => releaseDate = value; }
        public string ReviewSummary { get => reviewSummary; set => reviewSummary = value; }
        public double Price { get => price; set => price = value; }
        public List<string> Tags { get => tags; set => tags = value; }
        public bool Windows { get => windows; set => windows = value; }
        public bool Mac { get => mac; set => mac = value; }
        public bool Linux { get => linux; set => linux = value; }


        public Game()
        {

        }

        public string TagsString
        {
            get
            {
                if (Tags == null || Tags.Count == 0)
                {
                    return "";
                }
                return string.Join(",", Tags);
            }
        }


        public int InsertGame()
        {

            if (this == null)
            {
                return 0;
            }
            DBservices dbs = new DBservices();
            return dbs.InsertGame(this);

        }




        public int InsertMyGame(int userId,int gameId)
        {

            if (userId==0 || gameId == 0)
            {
                return 0;
            }
            DBservices dbs = new DBservices();
            return dbs.InsertMyGame(userId,gameId);

        }







        public List<Game> Read()
        {

            DBservices dbs = new DBservices();

            return dbs.ReadGames();
        }



        public List<string> GetAllTags()
        {
            DBservices dbs = new DBservices();

            return dbs.ReadAllTags();
        }


        public List<Game> GetByTags(string[] tags)
        {

            DBservices dbs = new DBservices();

            return dbs.ReadByTags(tags);

        }


        public Game GetById(int id)
        {
            DBservices dbs = new DBservices();

            return dbs.GetById(id);


        }






        public List<Game> GetByName(string name)
        {
            DBservices dbs = new DBservices();

            return dbs.GetByName(name);

        }




        public List<Game> SearchInMyGame(int id, string name)
        {
            DBservices dbs = new DBservices();

            return dbs.SearchInMyGame(id, name);

        }




        public bool UpdateGame(int id, Game updatedGame)
        {

            DBservices dbs = new DBservices();
            int result = dbs.UpdateGame(id, updatedGame);

            return result > 0;



        }




        public bool DeleteGame(int id)
        {

            DBservices dbs = new DBservices();
            int result = dbs.DeleteGame(id);

            return result > 0;



        }

    }
}