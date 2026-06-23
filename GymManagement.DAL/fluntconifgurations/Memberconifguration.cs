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
    public class Memberconifguration : Gymuserconifguration<Member>, IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(n => n.CreatedAt).HasColumnName("joindate").HasDefaultValueSql("getdate()");



            base.Configure(builder);
        }
    }
}
