using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_ASP_.NET_MVC_03___MVC04.GymManagementSystem.GymManagement.DAL.Repositoriess
{
    public interface IGenericRepository<T>
    {
        IEnumerable<T> GetAll();

        T GetById(int id);

        void Add(T entity);

        void Update(T entity);

        void Delete(T entity);
    }
}
