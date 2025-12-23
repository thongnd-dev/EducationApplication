using System.Data;

namespace EducationApplication.Domain.Interface.Repositories;

public interface IUserRepository
{
    DataTable GetAll();
    DataTable GetById(int id);
    int Insert(string name, int age);
    int Update(int id, string name, int age);
    int Delete(int id);
}
