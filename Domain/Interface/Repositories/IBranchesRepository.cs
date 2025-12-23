using EducationApplication.Domain.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Interface.Repositories
{
    public interface IBranchesRepository
    {
        List<Branch> GetAll();
        List<Branch> GetById(int id);
        string GetNameById(int id);
        int Insert(string branchName, string address, int phoneNumber, string email, bool isActive);
        int Update(int branchId, string branchName, string address, int phoneNumber, string email, bool isActive);
        int Delete(int branchId);
    }
}
