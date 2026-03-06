

using System.Data;
using Microsoft.Data.SqlClient;

namespace BookWebApi.Data
{
    
// This class is responsible for creating a Database Connection for Dapper
public class DapperContext
{

    //Accessing the Configuration settings
    private readonly IConfiguration _configuration;
    
    //Will Store the connectionString of the database connection
    private readonly string _connectionString;

    //Constructor : Gets the connection string from the appsettings.json
    public DapperContext(IConfiguration configuration)
    {
        _configuration = configuration;
        _connectionString = _configuration.GetConnectionString("BookUserConnection")!;
    }

    //Creates a new sql connection and dapper will use this to run queries
    public IDbConnection CreateConnection()
        => new SqlConnection(_connectionString);
}

}

   
