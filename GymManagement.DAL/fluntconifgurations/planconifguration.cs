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
    public class planconifguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.Name).HasColumnType("varchar").HasMaxLength(100);
            builder.Property(p => p.Description).HasColumnType("varchar").HasMaxLength(500);
            builder.Property(p => p.Price).HasColumnType("decimal(18,2)");
            builder.Property(p => p.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("CK_Plan_DurationDays", "durationdays BETWEEN 1 AND 365");
            });
        }
    }
}
