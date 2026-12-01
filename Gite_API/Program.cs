using System;
using Gite_API.DataAccesLayer;
using Microsoft.AspNetCore.OpenApi;
namespace Gite_API;

class Program
{
    static void Main(string[] args)
    {
        string connectionString = "Server=localhost,1433;Database=DatabaseGite;User Id=sa;Password=DevPassword123!;TrustServerCertificate=True;";
        Console.WriteLine(connectionString);
        DAL giteDal = new DAL(connectionString);
        
    }
}