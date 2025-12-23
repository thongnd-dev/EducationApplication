using EducationApplication.Domain.Interface.Common;
using Microsoft.Extensions.Configuration;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EducationApplication.Infrastructure.Data;

public class SqlService : ISqlService
{
    private readonly string _connStr;

    public SqlService(IConfiguration config)
    {
        _connStr = config.GetConnectionString("EducationApp")
            ?? throw new Exception("Connection string not found");
    }

    public DataTable Query(string sql, params SqlParameter[] parameters)
    {
        using SqlConnection conn = new SqlConnection(_connStr);
        using SqlCommand cmd = new SqlCommand(sql, conn);
        if (parameters != null)
            cmd.Parameters.AddRange(parameters);

        conn.Open();
        DataTable dt = new DataTable();
        dt.Load(cmd.ExecuteReader());

        return dt;
    }

    public int Execute(string sql, params SqlParameter[] parameters)
    {
        using SqlConnection conn = new SqlConnection(_connStr);
        using SqlCommand cmd = new SqlCommand(sql, conn);
        if (parameters != null)
            cmd.Parameters.AddRange(parameters);

        conn.Open();
        return cmd.ExecuteNonQuery();
    }
}
