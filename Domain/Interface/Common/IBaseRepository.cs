using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Interface.Common
{
    public interface IBaseRepository<T>
    {
        T GetById(int id);
        List<T> GetAll();
        int Insert(T entity);
        int Update(T entity);
        int Delete(int id);
    }

}
