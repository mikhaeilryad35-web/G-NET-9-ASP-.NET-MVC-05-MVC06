using G_NET_9_ASP_.NET_MVC_02.GymManagementSystem.GymManagement.DAL.Models;
using G_NET_9_ASP_.NET_MVC_03___MVC04.GymManagementSystem.GymManagement.DAL.Repositoriess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_ASP_.NET_MVC_03___MVC04.GymManagementSystem.GymManagement.DAL.UnitOfWork
{
    public interface IUnitOfWork
    {
        IGenericRepository<Member> Members { get; }
        IGenericRepository<Trainer> Trainers { get; }
        IGenericRepository<Plan> Plans { get; }

        int Complete();
    }
}
