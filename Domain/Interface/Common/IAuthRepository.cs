using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EducationApplication.Domain.Interface.Common
{
    public interface IAuthRepository
    {
        int Login(string username, string password);
        int Login(string username, string password, int brandId);
    }
}

