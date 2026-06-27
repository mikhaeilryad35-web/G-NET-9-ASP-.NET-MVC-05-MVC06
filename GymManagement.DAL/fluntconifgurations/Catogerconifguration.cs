using G_NET_9_ASP_.NET_MVC_02.GymManagementSystem.GymManagement.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_9_ASP_.NET_MVC_05___MVC066.GymManagement.DAL.fluntconifgurations
{
    public class Catogerconifguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Category> builder)
        {
            builder.Property(c => c.categoryname).HasMaxLength(50);
            builder.Property(c => c.CreatedAt).HasDefaultValueSql("getdate()");
            builder.HasData(
                new Category { id = 1, categoryname = "cardio" },
                   new Category { id = 2, categoryname = "strength" },
                   new Category { id = 3, categoryname = "flexibility" },
                   new Category { id = 4, categoryname = "balance" });
        }
    }
}
