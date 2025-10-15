using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ProjectManagmentSystem.Models
{
    public partial class ProjectManagmentSystemContext : DbContext
    {
        public ProjectManagmentSystemContext()
        {
        }

        public ProjectManagmentSystemContext(DbContextOptions<ProjectManagmentSystemContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Project> Projects { get; set; }
        public virtual DbSet<RefreshToken> RefreshTokens { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<RoleForEachPerson> RoleForEachPerson { get; set; }

        public virtual DbSet<Employee> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. 
            => optionsBuilder.UseSqlServer("Server=DESKTOP-OL3LG6I\\SQLEXPRESS;Database=ProjectManagmentSystem;Trusted_Connection=True;TrustServerCertificate=True;");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // --- Employee Table Mapping ---
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("Employee");

                entity.Property(e => e.E_Name)
                    .HasColumnName("E_Name"); 

                entity.Property(e => e.E_Password)
                    .HasColumnName("E_Password"); 

                entity.Property(e => e.Surname)
                    .HasColumnName("Surname");


            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("Roles");
                entity.HasKey(r => r.Id);
                entity.Property(r => r.RoleName)
                      .HasMaxLength(100)
                      .IsRequired();
            });

            modelBuilder.Entity<RoleForEachPerson>(entity =>
            {
                entity.ToTable("RoleForEachPerson");
                entity.HasKey(r => r.Id);

                entity.HasOne(r => r.Employee)
                      .WithMany(e => e.RoleForEachPeople)
                      .HasForeignKey(r => r.Employee_Id);

                entity.HasOne(r => r.Role)
                      .WithMany(rp => rp.RoleForEachPeople)
                      .HasForeignKey(r => r.Role_Id);
            });



            // --- Project Table Mapping ---
            modelBuilder.Entity<Project>(entity =>
            {
                entity.HasKey(e => e.ProjectId).HasName("PK__Projects__761ABEF068B8A62A");

                entity.Property(e => e.ProjectId).HasDefaultValueSql("(newid())");
                entity.Property(e => e.CreatedDate)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.ProjectName).HasMaxLength(100);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
