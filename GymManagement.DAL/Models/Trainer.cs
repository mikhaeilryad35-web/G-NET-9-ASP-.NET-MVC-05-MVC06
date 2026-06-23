using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_ASP_.NET_MVC_02.GymManagementSystem.GymManagement.DAL.Models
{
    public enum Specialty
    {
        GeneralFitness,
        Yoga,
        Boxing,
        CrossFit
    }
    public class Trainer : GymUser
    {
        public Specialty Specialty { get; set; }

        public DateTime HireDate { get; set; }

        public ICollection<Session> Sessions { get; set; }
    }
}
}
