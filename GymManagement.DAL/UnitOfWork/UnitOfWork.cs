using G_NET_9_ASP_.NET_MVC_02.GymManagementSystem.GymManagement.DAL.Models;
using G_NET_9_ASP_.NET_MVC_03___MVC04.GymManagementSystem.GymManagement.DAL.Repositoriess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_ASP_.NET_MVC_03___MVC04.GymManagementSystem.GymManagement.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DbContext _context;

        public UnitOfWork(DbContext context)
        {
            _context = context;

            Members = new GenericRepository<Member>(context);
            Trainers = new GenericRepository<Trainer>(context);
            Plans = new GenericRepository<Plan>(context);
        }

        public IGenericRepository<Member> Members { get; }

        public IGenericRepository<Trainer> Trainers { get; }

        public IGenericRepository<Plan> Plans { get; }

        public int Complete()
            => _context.SaveChanges();
    }
}
