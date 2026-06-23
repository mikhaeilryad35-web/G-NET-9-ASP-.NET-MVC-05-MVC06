using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_ASP_.NET_MVC_02.GymManagementSystem.GymManagement.DAL.Models
{
    public class Session
    {
        public int Id { get; set; }

        public string Description { get; set; }

        public int Capacity { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int TrainerId { get; set; }

        public Trainer Trainer { get; set; }

        public int CategoryId { get; set; }

        public Category Category { get; set; }

        public ICollection<Booking> Bookings { get; set; }
    }
}
