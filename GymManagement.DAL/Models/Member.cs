using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_ASP_.NET_MVC_02.GymManagementSystem.GymManagement.DAL.Models
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }

        public DateTime JoinDate { get; set; }

        public HealthRecord HealthRecord { get; set; }

        public ICollection<Membership> Memberships { get; set; }

        public ICollection<Booking> Bookings { get; set; }
    }
}
