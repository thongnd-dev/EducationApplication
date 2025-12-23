using System.Data;
using System.Data.SqlClient;

namespace EducationApplication.Domain.Interface.Common;

public interface ISqlService
{
    DataTable Query(string sql, params SqlParameter[] parameters);
    int Execute(string sql, params SqlParameter[] parameters);
}
