using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_ASP_.NET_MVC_02.GymManagementSystem.GymManagement.DAL.Models
{
    public class HealthRecord
    {
        public int Id { get; set; }

        public double Height { get; set; }

        public double Weight { get; set; }

        public string BloodType { get; set; }

        public string Note { get; set; }

        public DateTime LastUpdate { get; set; }

        public int MemberId { get; set; }

        public Member Member { get; set; }
    }
}
}
