using EducationApplication.Domain.Interface.Common;
using EducationApplication.Domain.Interface.Repositories;
using EducationApplication.Domain.Models;
using EducationApplication.Infrastructure.Mapping;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Infrastructure.Repositories
{
    public class BranchesRepository: IBranchesRepository
    {
        private readonly ISqlService _sql;

        public BranchesRepository(ISqlService sql)
        {
            _sql = sql;
        }
        public List<Branch> GetAll()
        {
            return DataMapper.MapToList<Branch>(_sql.Query("SELECT * FROM Branches"));
        }

        public List<Branch> GetById(int id)
        {
            return DataMapper.MapToList<Branch>(_sql.Query(
                "SELECT * FROM Branches WHERE BranchId = @Id",
                new SqlParameter("@Id", id)));
        }
        public string GetNameById(int id)
        {
            DataTable dt = _sql.Query(
                "SELECT * FROM Branches WHERE BranchId = @Id",
                new SqlParameter("@Id", id));
            return dt.Rows[0]["BranchName"].ToString();
        }
        public int Insert(string branchName, string address, int phoneNumber, string email, bool isActive)
        {
            return _sql.Execute(
                "INSERT INTO Branches (BranchName, Address,PhoneNumber,Email,IsActive) " +
                "VALUES (@branchName, @address,@phoneNumber,@email, @isActive)",
                new SqlParameter("@branchName", branchName),
                new SqlParameter("@address", address),
                new SqlParameter("@phoneNumber", phoneNumber),
                new SqlParameter("@email", email),
                new SqlParameter("@isActive", isActive));
        }

        public int Update(int id, string branchName, string address, int phoneNumber, string email, bool isActive)
        {
            return _sql.Execute(
                "UPDATE Branches SET BranchName=@branchName, Address=@address, PhoneNumber=@phoneNumber, Email=@email, IsActive=@isActive WHERE Id=@Id",
                new SqlParameter("@branchName", branchName),
                new SqlParameter("@address", address),
                new SqlParameter("@phoneNumber", phoneNumber),
                new SqlParameter("@email", email),
                new SqlParameter("@isActive", isActive));
        }

        public int Delete(int id)
        {
            return _sql.Execute(
                "DELETE FROM Branches WHERE Id = @Id",
                new SqlParameter("@Id", id));
        }
    }
}
