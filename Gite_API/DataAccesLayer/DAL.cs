using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
namespace Gite_API.DataAccesLayer;
using Microsoft.Data.SqlClient;
public class DAL
{
    public SqlConnection Connection { get; private set; }
    public string ConnectionString { get; private set; }

    public DAL(string connectionString)
    {
        Connection = new SqlConnection(connectionString);
        ConnectionString = connectionString;
    }
    private SqlCommand CreatePrepairedStatement(string prepairedStatementString, List<SqlParameter> parameters)
    {
        SqlCommand prepairedStatement = new SqlCommand();
        prepairedStatement.Connection = Connection;
        prepairedStatement.CommandText = prepairedStatementString;
        foreach (SqlParameter p in parameters)
        { 
            prepairedStatement.Parameters.Add(p);
        } 
        return prepairedStatement;
    }
}