using G_NET_9_ASP_.NET_MVC_02.GymManagementSystem.GymManagement.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_ASP_.NET_MVC_05___MVC066.GymManagement.DAL.fluntconifgurations
{
    public class Boohingconifgurtion : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.Ignore(m => m.id);
            builder.Property(m => m.CreatedAt).HasColumnName("Bookingdate").HasDefaultValueSql("getdate()");
            builder.HasKey(m => new { m.SessionId, m.MemberId });
        }
    }
}
