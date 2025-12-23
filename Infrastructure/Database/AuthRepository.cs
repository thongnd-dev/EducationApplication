using EducationApplication.Domain.Interface.Common;
using System.Data;
using System.Data.SqlClient;

namespace EducationApplication.Infrastructure.Data;

public class AuthRepository : IAuthRepository
{
    private readonly ISqlService _sql;

    public AuthRepository(ISqlService sql)
    {
        _sql = sql;
    }

    public int Login(string username, string password, int brandId)
    {
        var dt = _sql.Query(
            "SELECT TOP 1 UserID FROM Users WHERE UserName=@u AND PasswordSalt=@p AND BranchId = @b",
            new SqlParameter("@u", username),
            new SqlParameter("@p", username),
            new SqlParameter("@b", brandId)
        );

        int count = Convert.ToInt32(dt.Rows[0][0]);
        return count;
    }
    public int Login(string username, string password)
    {
        var dt = _sql.Query(
            "SELECT TOP 1 UserID FROM Users WHERE UserName=@u",
            new SqlParameter("@u", username),
            new SqlParameter("@p", username)
        );

        int count = Convert.ToInt32(dt.Rows[0][0]);
        return count;
    }
    public DataTable GetFacilitiesUser()
    {
        return new DataTable();
    }
}
