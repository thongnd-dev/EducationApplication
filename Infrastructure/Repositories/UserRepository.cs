using EducationApplication.Domain.Interface.Common;
using EducationApplication.Domain.Interface.Repositories;
using System.Data;
using System.Data.SqlClient;

namespace EducationApplication.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ISqlService _sql;

    public UserRepository(ISqlService sql)
    {
        _sql = sql;
    }

    public DataTable GetAll()
    {
        return _sql.Query("SELECT * FROM Users");
    }

    public DataTable GetById(int id)
    {
        return _sql.Query(
            "SELECT * FROM Users WHERE Id = @Id",
            new SqlParameter("@Id", id));
    }

    public int Insert(string name, int age)
    {
        return _sql.Execute(
            "INSERT INTO Users (Name, Age) VALUES (@Name, @Age)",
            new SqlParameter("@Name", name),
            new SqlParameter("@Age", age));
    }

    public int Update(int id, string name, int age)
    {
        return _sql.Execute(
            "UPDATE Users SET Name=@Name, Age=@Age WHERE Id=@Id",
            new SqlParameter("@Id", id),
            new SqlParameter("@Name", name),
            new SqlParameter("@Age", age));
    }

    public int Delete(int id)
    {
        return _sql.Execute(
            "DELETE FROM Users WHERE Id = @Id",
            new SqlParameter("@Id", id));
    }
}
