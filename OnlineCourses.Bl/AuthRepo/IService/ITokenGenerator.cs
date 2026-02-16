using OnlineCourses.Db.Model.AuthModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineCourses.Bl.AuthRepo.IService
{
    public interface ITokenGenerator
    {
        string GenerateToken(ApplicationUser user, string role);
    }
}
