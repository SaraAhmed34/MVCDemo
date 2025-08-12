using Demo.DataAccess.Models.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DataAccess.Data.Configrations
{
    public class BaseEntityConfigrations<T> : IEntityTypeConfiguration<T> where T : BaseClass
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(D => D.CreadedOn).HasDefaultValueSql("GETDATE()");
            builder.Property(D => D.LastModifiedOn).HasComputedColumnSql("GETDATE()");
        }
    }
}
