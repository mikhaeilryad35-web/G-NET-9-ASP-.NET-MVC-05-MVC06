using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_ASP_.NET_MVC_02.GymManagementSystem.GymManagement.DAL.Models
{
    public class Booking
    {
        public int MemberId { get; set; }

        public Member Member { get; set; }

        public int SessionId { get; set; }

        public Session Session { get; set; }

        public DateTime BookingDate { get; set; }

        public bool IsAttended { get; set; }
    }
}
