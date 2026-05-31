using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Text;
using FirstHomeworkGame.BL;
using FirstHomeworkGame.Controllers;
using BCrypt.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration.UserSecrets;



/// <summary>
/// DBServices is a class created by me to provides some DataBase Services
/// </summary>
public class DBservices
{

    public DBservices()
    {

    }

    //--------------------------------------------------------------------------------------------------
    // This method creates a connection to the database according to the connectionString name in the web.config 
    //--------------------------------------------------------------------------------------------------
    public SqlConnection connect(String conString)
    {

        // read the connection string from the configuration file
        IConfigurationRoot configuration = new ConfigurationBuilder()
        .AddJsonFile("appsettings.json").Build();
        string cStr = configuration.GetConnectionString(conString);
        SqlConnection con = new SqlConnection(cStr);
        con.Open();
        return con;
    }


    //--------------------------------------------------------------------------------------------------
    // This method inserts a game to the game  table 
    //--------------------------------------------------------------------------------------------------
    public int InsertGame(Game game)
    {

        

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@name", game.name);
        paramDic.Add("@steamUrl", game.steamUrl);
        paramDic.Add("@image", game.image);
        paramDic.Add("@releaseDate", game.releaseDate);
        paramDic.Add("@reviewSummary", game.reviewSummary);
        paramDic.Add("@price", game.price);
        paramDic.Add("@windows", game.windows);
        paramDic.Add("@mac", game.mac);
        paramDic.Add("@linux", game.linux);

        string tagsAsCsv = (game.tags != null && game.tags.Count > 0) ? string.Join(",", game.tags) : "";
        paramDic.Add("@tags", tagsAsCsv);



        cmd = CreateCommandWithStoredProcedureGeneral("spInsertGame", con, paramDic);          // create the command

        try
        {
            object result = cmd.ExecuteScalar(); // execute the command
            if (result != null)
            {
                return Convert.ToInt32(result);
            }
            return 0;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }






    //--------------------------------------------------------------------------------------------------
    // This method inserts a game to the game  UserGametable 
    //--------------------------------------------------------------------------------------------------
    public int InsertMyGame(int userId,int gameId)
    {



        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@userId", userId);
        paramDic.Add("@gameId", gameId);

        cmd = CreateCommandWithStoredProcedureGeneral("spInsertMyGame", con, paramDic);          // create the command

        try
        {
            object result = cmd.ExecuteScalar(); // execute the command
            if (result != null && result != DBNull.Value)
            {
                return Convert.ToInt32(result);
            }
            return 0;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }









    //--------------------------------------------------------------------------------------------------
    // This method Reads all games from the games and tags tables 
    //--------------------------------------------------------------------------------------------------
    public List<Game> ReadGames()
    {
        SqlConnection con;
        SqlCommand cmd;
        List<Game> games = new List<Game>();

        try
        {
            con = connect("myProjDB"); 
        }
        catch (Exception ex)
        {
            throw (ex);
        }

        cmd = CreateCommandWithStoredProcedureGeneral("spReadGames", con, null); 
        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

        try
        {
            while (dataReader.Read())
            {
                int gameId = Convert.ToInt32(dataReader["GameID"]);

                Game g = games.FirstOrDefault(x => x.Id == gameId);

                if (g == null)
                {
                    g = new Game(); 

                    g.id = gameId;
                    g.name = dataReader["Name"].ToString();
                    g.steamUrl = dataReader["steamUrl"].ToString();
                    g.image = dataReader["image"].ToString();
                    g.releaseDate = dataReader["releaseDate"].ToString();
                    g.reviewSummary = dataReader["reviewSummary"].ToString();
                    g.price = Convert.ToDouble(dataReader["price"]);
                    g.windows = Convert.ToBoolean(dataReader["windows"]);
                    g.mac = Convert.ToBoolean(dataReader["mac"]);
                    g.linux = Convert.ToBoolean(dataReader["linux"]);

                    g.tags = new List<string>();

                    games.Add(g);
                }

                if (dataReader["tagName"] != DBNull.Value)
                {
                    string currentTag = dataReader["tagName"].ToString();
                    g.tags.Add(currentTag);
                }
            }

            return games;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }
    }







    //--------------------------------------------------------------------------------------------------
    // This method Reads all  tags
    //--------------------------------------------------------------------------------------------------
    public List<string> ReadAllTags()
    {
        SqlConnection con;
        SqlCommand cmd;
        List<string> tags = new List<string>();

        try
        {
            con = connect("myProjDB");
        }
        catch (Exception ex)
        {
            throw (ex);
        }

        cmd = CreateCommandWithStoredProcedureGeneral("spReadAllTags", con, null);
        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

        try
        {
            while (dataReader.Read())
            {

                if (dataReader["tagName"] != DBNull.Value)
                {
                    string currentTag = dataReader["tagName"].ToString();
                    tags.Add(currentTag);
                }



            }

            return tags;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }
    }






    //--------------------------------------------------------------------------------------------------
    // This method Reads games by tag
    //--------------------------------------------------------------------------------------------------
    public List<Game> ReadByTags(string[] tags)
    {
        SqlConnection con;
        SqlCommand cmd;
        List<Game> games = new List<Game>();

        try
        {
            con = connect("myProjDB");
        }
        catch (Exception ex)
        {
            throw (ex);
        }

        string tagsCommaSeparated = string.Join(",", tags);

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic["tags"] = tagsCommaSeparated;

        cmd = CreateCommandWithStoredProcedureGeneral("spReadByTags", con, paramDic);
        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

        try
        {
            while (dataReader.Read())
            {

                int gameId = Convert.ToInt32(dataReader["GameID"]);

                Game g = games.FirstOrDefault(x => x.Id == gameId);

                if (g == null)
                {
                    g = new Game();

                    g.id = gameId;
                    g.name = dataReader["Name"].ToString();
                    g.steamUrl = dataReader["steamUrl"].ToString();
                    g.image = dataReader["image"].ToString();
                    g.releaseDate = dataReader["releaseDate"].ToString();
                    g.reviewSummary = dataReader["reviewSummary"].ToString();
                    g.price = Convert.ToDouble(dataReader["price"]);
                    g.windows = Convert.ToBoolean(dataReader["windows"]);
                    g.mac = Convert.ToBoolean(dataReader["mac"]);
                    g.linux = Convert.ToBoolean(dataReader["linux"]);

                    g.tags = new List<string>();

                    games.Add(g);
                }

                if (dataReader["tagName"] != DBNull.Value)
                {
                    string currentTag = dataReader["tagName"].ToString();
                    g.tags.Add(currentTag);
                }



            }

            return games;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }
    }

















    //--------------------------------------------------------------------------------------------------
    // This method Reads all games from name
    //--------------------------------------------------------------------------------------------------


    public List <Game> GetByName(string name)
    {
        SqlConnection con;
        SqlCommand cmd;
        List<Game> games = new List<Game>();

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }


        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@name", name);

        cmd = CreateCommandWithStoredProcedureGeneral("spReadGamesByName", con, paramDic); // create the command
        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

        try
        {
            while (dataReader.Read())
            {
                int gameId = Convert.ToInt32(dataReader["GameID"]);

                Game g = games.FirstOrDefault(x => x.Id == gameId);

                if (g == null)
                {
                    g = new Game(); 

                    g.Id = gameId;
                    g.Name = dataReader["Name"].ToString();
                    g.SteamUrl = dataReader["steamUrl"].ToString();
                    g.Image = dataReader["image"].ToString();
                    g.ReleaseDate = dataReader["releaseDate"].ToString();
                    g.ReviewSummary = dataReader["reviewSummary"].ToString();
                    g.Price = Convert.ToDouble(dataReader["price"]);
                    g.Windows = Convert.ToBoolean(dataReader["windows"]);
                    g.Mac = Convert.ToBoolean(dataReader["mac"]);
                    g.Linux = Convert.ToBoolean(dataReader["linux"]);

                    g.Tags = new List<string>();

                    games.Add(g);
                }

                if (dataReader["tagName"] != DBNull.Value)
                {
                    string currentTag = dataReader["tagName"].ToString();
                    g.Tags.Add(currentTag);
                }
            }

            return games;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }









    //--------------------------------------------------------------------------------------------------
    // This method Reads all my games from name
    //--------------------------------------------------------------------------------------------------


    public List<Game> SearchInMyGame(int id,string name)
    {
        SqlConnection con;
        SqlCommand cmd;
        List<Game> games = new List<Game>();

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }


        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic["@id"] = id;
        paramDic["@name"] = name;

        cmd = CreateCommandWithStoredProcedureGeneral("spReadMyGamesByName", con, paramDic); // create the command
        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

        try
        {
            while (dataReader.Read())
            {
                int gameId = Convert.ToInt32(dataReader["GameID"]);

                Game g = games.FirstOrDefault(x => x.Id == gameId);

                if (g == null)
                {
                    g = new Game();

                    g.Id = gameId;
                    g.Name = dataReader["Name"].ToString();
                    g.SteamUrl = dataReader["steamUrl"].ToString();
                    g.Image = dataReader["image"].ToString();
                    g.ReleaseDate = dataReader["releaseDate"].ToString();
                    g.ReviewSummary = dataReader["reviewSummary"].ToString();
                    g.Price = Convert.ToDouble(dataReader["price"]);
                    g.Windows = Convert.ToBoolean(dataReader["windows"]);
                    g.Mac = Convert.ToBoolean(dataReader["mac"]);
                    g.Linux = Convert.ToBoolean(dataReader["linux"]);

                    g.Tags = new List<string>();

                    games.Add(g);
                }

                if (dataReader["tagName"] != DBNull.Value)
                {
                    string currentTag = dataReader["tagName"].ToString();
                    g.Tags.Add(currentTag);
                }
            }

            return games;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }



    //--------------------------------------------------------------------------------------------------
    // This method Reads all games from id
    //--------------------------------------------------------------------------------------------------
    public Game GetById(int id)
    {
        SqlConnection con;
        SqlCommand cmd;
        List<Game> games = new List<Game>(); // הרשימה משמשת רק זמנית לצורך איסוף התגיות מהלולאה

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@id", id);

        // תיקון באג: שלחנו את paramDic במקום null כדי שהפרמטר באמת יעבור ל-SQL
        cmd = CreateCommandWithStoredProcedureGeneral("spReadGamesById", con, paramDic);
        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

        try
        {
            while (dataReader.Read())
            {
                int gameId = Convert.ToInt32(dataReader["GameID"]);

                Game g = games.FirstOrDefault(x => x.Id == gameId);

                if (g == null)
                {
                    g = new Game();

                    g.id = gameId;
                    g.name = dataReader["Name"].ToString();
                    g.steamUrl = dataReader["steamUrl"].ToString();
                    g.image = dataReader["image"].ToString();
                    g.releaseDate = dataReader["releaseDate"].ToString();
                    g.reviewSummary = dataReader["reviewSummary"].ToString();
                    g.price = Convert.ToDouble(dataReader["price"]);
                    g.windows = Convert.ToBoolean(dataReader["windows"]);
                    g.mac = Convert.ToBoolean(dataReader["mac"]);
                    g.linux = Convert.ToBoolean(dataReader["linux"]);

                    g.tags = new List<string>();

                    games.Add(g);
                }

                if (dataReader["tagName"] != DBNull.Value)
                {
                    string currentTag = dataReader["tagName"].ToString();
                    g.tags.Add(currentTag);
                }
            }

            // התיקון של שגיאת הקומפילציה: מחזירים את המשחק הראשון שנמצא (או null אם לא נמצא)
            return games.FirstOrDefault();
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }
    }



    //--------------------------------------------------------------------------------------------------
    // This method update a game
    //--------------------------------------------------------------------------------------------------
    public int UpdateGame(int id ,Game game)
    {

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@id", id);
        paramDic.Add("@name", game.name);
        paramDic.Add("@steamUrl", game.steamUrl);
        paramDic.Add("@image", game.image);
        paramDic.Add("@releaseDate", game.releaseDate);
        paramDic.Add("@reviewSummary", game.reviewSummary);
        paramDic.Add("@price", game.price);
        paramDic.Add("@windows", game.windows);
        paramDic.Add("@mac", game.mac);
        paramDic.Add("@linux", game.linux);
        string tagsAsCsv = (game.tags != null && game.tags.Count > 0) ? string.Join(",", game.tags) : "";
        paramDic.Add("@tags", tagsAsCsv);



        cmd = CreateCommandWithStoredProcedureGeneral("spUpdateGame", con, paramDic);          // create the command

        try
        {
            object result = cmd.ExecuteScalar(); // execute the command
            if (result != null && result != DBNull.Value)
            {
                return Convert.ToInt32(result);
            }
            return 0;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }





    //--------------------------------------------------------------------------------------------------
    // This method delete a game
    //--------------------------------------------------------------------------------------------------
    public int DeleteGame(int id)
    {

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@id", id);

        cmd = CreateCommandWithStoredProcedureGeneral("spDeleteGame", con, paramDic);          // create the command

        try
        {
            object result = cmd.ExecuteScalar(); if (result != null)
            {
                return Convert.ToInt32(result); // יחזיר 1 אם נמחק, 0 אם לא נמצא
            }

            return 0;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }



    //--------------------------------------------------------------------------------------------------
    // This method inserts a user into the users table 
    // the model CCEC - Connect, Create Command, Execute, Close
    //--------------------------------------------------------------------------------------------------
    public int Register(User user)
    {

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@name", user.name);
        paramDic.Add("@email", user.email);
        paramDic.Add("@password", user.password);
        paramDic.Add("@active", user.active);


    cmd = CreateCommandWithStoredProcedureGeneral("spRegisterUser", con, paramDic);          // create the command

        try
        {
            int numEffected = cmd.ExecuteNonQuery(); // execute the command
            return numEffected;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }






    public (int id, string name, string email) login(string email, string password)
    {
        SqlConnection con;
        SqlCommand cmd;

        int userId = 0;
        string userName = null;
        string userEmail = null;

        try
        {
            con = connect("myProjDB");
        }
        catch (Exception ex)
        {
            throw ex;
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@email", email);

        cmd = CreateCommandWithStoredProcedureGeneral("spLoginUser", con, paramDic);
        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

        try
        {
            while (dataReader.Read())
            {
                string hashedPassword = dataReader["password"].ToString();

                if (BCrypt.Net.BCrypt.Verify(password, hashedPassword))
                {
                    userId = Convert.ToInt32(dataReader["id"]);
                    userName = dataReader["name"].ToString();
                    userEmail = dataReader["email"].ToString();
                }
            }

            return (userId, userName, userEmail);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (con != null)
                con.Close();
        }
    }







    public List<User> ReadUsers()
    {

        SqlConnection con;
        SqlCommand cmd;
        List<User> user = new List<User>();


        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }


        cmd = CreateCommandWithStoredProcedureGeneral("spReadUsers", con, null);          // create the command

        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);


        try
        {

            while (dataReader.Read())
            {
                User u = new User();
                u.Id = Convert.ToInt32(dataReader["Id"]);
                u.name = dataReader["name"].ToString();
                u.email = dataReader["email"].ToString();
                u.password = dataReader["password"].ToString();
                u.Active=Convert.ToBoolean(dataReader["active"]);
                user.Add(u);
            }

            return user;


        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }



        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }





    //--------------------------------------------------------------------------------------------------
    // This method Reads all games of a scecific user from the games and tags tables 
    //--------------------------------------------------------------------------------------------------
    public List<Game> ReadUsersGames(int id)
    {
        SqlConnection con;
        SqlCommand cmd;
        List<Game> games = new List<Game>();

        try
        {
            con = connect("myProjDB");
        }
        catch (Exception ex)
        {
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@id", id);

        cmd = CreateCommandWithStoredProcedureGeneral("spUserGames", con, paramDic);
        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

        try
        {
            while (dataReader.Read())
            {
                int gameId = Convert.ToInt32(dataReader["GameID"]);

                Game g = games.FirstOrDefault(x => x.Id == gameId);

                if (g == null)
                {
                    g = new Game();

                    g.id = gameId;
                    g.name = dataReader["Name"].ToString();
                    g.steamUrl = dataReader["steamUrl"].ToString();
                    g.image = dataReader["image"].ToString();
                    g.releaseDate = dataReader["releaseDate"].ToString();
                    g.reviewSummary = dataReader["reviewSummary"].ToString();
                    g.price = Convert.ToDouble(dataReader["price"]);
                    g.windows = Convert.ToBoolean(dataReader["windows"]);
                    g.mac = Convert.ToBoolean(dataReader["mac"]);
                    g.linux = Convert.ToBoolean(dataReader["linux"]);

                    g.tags = new List<string>();

                    games.Add(g);
                }

                if (dataReader["tagName"] != DBNull.Value)
                {
                    string currentTag = dataReader["tagName"].ToString();
                    g.tags.Add(currentTag);
                }
            }

            return games;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }
    }








    //--------------------------------------------------------------------------------------------------
    // This method recommended all games of a scecific user from the games and tags tables 
    //--------------------------------------------------------------------------------------------------
    public List<Game> ReadRecommendedGames(int id)
    {
        SqlConnection con;
        SqlCommand cmd;
        List<Game> games = new List<Game>();

        try
        {
            con = connect("myProjDB");
        }
        catch (Exception ex)
        {
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@id", id);

        cmd = CreateCommandWithStoredProcedureGeneral("spGetRecommendedGames", con, paramDic);
        SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);

        try
        {
            while (dataReader.Read())
            {
                int gameId = Convert.ToInt32(dataReader["GameID"]);

                Game g = games.FirstOrDefault(x => x.id == gameId);

                if (g == null)
                {
                    g = new Game();

                    g.id = gameId;
                    g.name = dataReader["Name"].ToString();
                    g.steamUrl = dataReader["steamUrl"].ToString();
                    g.image = dataReader["image"].ToString();
                    g.releaseDate = dataReader["releaseDate"].ToString();
                    g.reviewSummary = dataReader["reviewSummary"].ToString();
                    g.price = Convert.ToDouble(dataReader["price"]);
                    g.windows = Convert.ToBoolean(dataReader["windows"]);
                    g.mac = Convert.ToBoolean(dataReader["mac"]);
                    g.linux = Convert.ToBoolean(dataReader["linux"]);

                    g.tags = new List<string>();

                    games.Add(g);
                }

                if (dataReader["tagName"] != DBNull.Value)
                {
                    string currentTag = dataReader["tagName"].ToString();
                    g.tags.Add(currentTag);
                }
            }

            return games;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }
        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }
    }













    //--------------------------------------------------------------------------------------------------
    // This method update a user
    //--------------------------------------------------------------------------------------------------
    public int UpdateUser(int id, string name, string password)
    {

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@id", id);
        paramDic.Add("@name", name);
        paramDic.Add("@password", password);
        

        cmd = CreateCommandWithStoredProcedureGeneral("spUpdateUserS", con, paramDic);          // create the command

        try
        {
            object result = cmd.ExecuteScalar(); 
            {
                return Convert.ToInt32(result); // יחזיר 1 אם נמחק, 0 אם לא נמצא
            }

        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }













    //--------------------------------------------------------------------------------------------------
    // This method deletes a user from the users table 
    //--------------------------------------------------------------------------------------------------
    public int DeleteUser(int id)
    {

        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); // create the connection
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@Id", id);


        cmd = CreateCommandWithStoredProcedureGeneral("spDeleteUser", con, paramDic);          // create the command

        try
        {
            object result = cmd.ExecuteScalar(); if (result != null)
            {
                return Convert.ToInt32(result); // יחזיר 1 אם נמחק, 0 אם לא נמצא
            }

            return 0;
        }
        catch (Exception ex)
        {
            // write to log
            throw (ex);
        }

        finally
        {
            if (con != null)
            {
                // close the db connection
                con.Close();
            }
        }

    }




    //--------------------------------------------------------------------------------------------------
    // This method adds a game to a specific user's collection along with its tags
    //--------------------------------------------------------------------------------------------------
    public int AddGameToUserCollection(int userId, Game game)
    {
        SqlConnection con;
        SqlCommand cmd;

        try
        {
            con = connect("myProjDB"); 
        }
        catch (Exception ex)
        {
            throw (ex);
        }

        Dictionary<string, object> paramDic = new Dictionary<string, object>();
        paramDic.Add("@userId", userId);
        paramDic.Add("@gameId", game.Id);

        cmd = CreateCommandWithStoredProcedureGeneral("spAddGameToUserCollection", con, paramDic);

        try
        {
            int result = Convert.ToInt32(cmd.ExecuteScalar());
            return result;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (con != null)
            {
                con.Close();
            }
        }
    }






    //---------------------------------------------------------------------------------
    // Create the SqlCommand
    //---------------------------------------------------------------------------------
    private SqlCommand CreateCommandWithStoredProcedureGeneral(String spName, SqlConnection con, Dictionary<string, object> paramDic)
    {

        SqlCommand cmd = new SqlCommand(); // create the command object

        cmd.Connection = con;              // assign the connection to the command object

        cmd.CommandText = spName;      // can be Select, Insert, Update, Delete 

        cmd.CommandTimeout = 10;           // Time to wait for the execution' The default is 30 seconds

        cmd.CommandType = System.Data.CommandType.StoredProcedure; // the type of the command, can also be text

        if (paramDic != null)
            foreach (KeyValuePair<string, object> param in paramDic)
            {
                cmd.Parameters.AddWithValue(param.Key, param.Value);

            }


        return cmd;
    }




}
