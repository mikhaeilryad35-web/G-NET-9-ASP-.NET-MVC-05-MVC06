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
    public class MemberShipconifgurtion : IEntityTypeConfiguration<MeberShip>
    {
        public void Configure(EntityTypeBuilder<MeberShip> builder)
        {
            builder.HasKey(x => x.id);
            builder.Property(x => x.CreatedAt).HasColumnName("Stratdate").HasDefaultValueSql("GETDATE()");
        }
    }
}
