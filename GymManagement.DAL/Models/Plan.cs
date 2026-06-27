using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_ASP_.NET_MVC_02.GymManagementSystem.GymManagement.DAL.Models
{
    public class Plan
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public int DurationDays { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; }

        public ICollection<Membership> Memberships { get; set; }
    }
}
