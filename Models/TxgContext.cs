using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace txg_231230756_de01.Models;

public partial class TxgContext : DbContext
{
    public TxgContext()
    {
    }

    public TxgContext(DbContextOptions<TxgContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TxgComputer> TxgComputers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-LQAGRB3F;Database=TranXuanGiap_231230756_de01;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TxgComputer>(entity =>
        {
            entity.HasKey(e => e.TxgComId).HasName("PK__TxgCompu__36B1637B3228420D");

            entity.ToTable("TxgComputer");

            entity.Property(e => e.TxgComId)
                .ValueGeneratedNever()
                .HasColumnName("txgComId");
            entity.Property(e => e.TxgComImage)
                .HasMaxLength(255)
                .HasColumnName("txgComImage");
            entity.Property(e => e.TxgComName)
                .HasMaxLength(100)
                .HasColumnName("txgComName");
            entity.Property(e => e.TxgComPrice)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("txgComPrice");
            entity.Property(e => e.TxgComSatus).HasColumnName("txgComSatus");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
