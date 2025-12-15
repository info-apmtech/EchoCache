using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Data
{
    public class EchoCacheDbContext : DbContext
    {
        public EchoCacheDbContext(DbContextOptions<EchoCacheDbContext> options)
            : base(options)
        {
        }

        public DbSet<CallRecordsInformation> CallRecordInfo { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //modelBuilder.Entity<CallRecordsInformation>(entity =>
            //{
            //    entity.ToTable("CallRecords");

            //    entity.HasKey(e => e.Id);

            //    entity.Property(e => e.Id)
            //          .IsRequired()
            //          .HasMaxLength(50);

            //    entity.Property(e => e.ClientNumber).HasMaxLength(50);
            //    entity.Property(e => e.AgentName).HasMaxLength(100);
            //});
        }
    }
}
