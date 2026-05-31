using BCrypt.Net;

namespace FirstHomeworkGame.BL
{
    public class User
    {

        public int id;
        public string name;
        public string email;
        public string password;
        public bool active ;

        public static List<User> UsersList = new List<User>();

        public User(int id, string name, string email, string password, bool active=true)
        {
            this.id = id;
            this.name = name;
            this.email = email;
            this.password = password;
            this.active = active;
        }

        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Email { get => email; set => email = value; }
        public string Password { get => password; set => password = value; }

        public bool Active { get => active; set => active = value; }


        public User()
        {
            this.active=true;
        }


        public (int id, string name, string email) Login(string email, string password)
        {
            DBservices dbs = new DBservices();

            return dbs.login(email, password);
            
        }





        public int Register()
        {

            if (this == null)
            {
                return 0;
            }


            DBservices dbs = new DBservices();
            this.password = BCrypt.Net.BCrypt.HashPassword(this.password);
            return dbs.Register(this);

            


        }


        public List<User> Read()
        {
            DBservices dbs = new DBservices();

           return dbs.ReadUsers();
        }



        public bool AddGameToCollection(int userId,Game game)
        {
            DBservices dbs = new DBservices();
            int result = dbs.AddGameToUserCollection(userId, game);
            return result > 0;
        }


        public bool UpdateUser(int id, string name, string password)
        {

            DBservices dbs = new DBservices();
            password = BCrypt.Net.BCrypt.HashPassword(password);

            int result = dbs.UpdateUser(id, name,password);

            return result > 0;


        }


        public List<Game> ReadUsersGames(int id)
        {
            DBservices dbs = new DBservices();

            return dbs.ReadUsersGames(id);
        }



        public List<Game> ReadRecommendedGames(int id)
        {
            DBservices dbs = new DBservices();

            return dbs.ReadRecommendedGames(id);
        }








        public bool DeleteUser(int id)
        {

            DBservices dbs = new DBservices();
            int result = dbs.DeleteGame(id);

            return result > 0;



        }
    }
}

        
