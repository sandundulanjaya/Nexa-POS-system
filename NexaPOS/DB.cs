using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Data;

public class DB
{
    DataSet ds;

    public DB()
    {
        ds = new DataSet();
    }

    public string QueryScalar(string Query)
    {
        string str = null;
        MySqlConnection mySqlConnection = new MySqlConnection(ConfigurationManager.ConnectionStrings["ConString"].ToString());
        MySqlCommand mySqlCommand = new MySqlCommand(Query, mySqlConnection);

        try
        {
            mySqlConnection.Open();
            object result = mySqlCommand.ExecuteScalar();
            if (result != null)
            {
                str = result.ToString();
            }
            else
            {
                str = "0"; // Default value in case of null
            }
        }
        catch (Exception ex)
        {
            // Log or handle the exception as needed
            Console.WriteLine($"An error occurred: {ex.Message}");
            str = "0"; // Default value in case of an exception
        }
        finally
        {
            mySqlCommand.Dispose();
            mySqlConnection.Close();
            mySqlConnection.Dispose();
        }

        return str;
    }


}