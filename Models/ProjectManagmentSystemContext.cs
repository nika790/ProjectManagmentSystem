using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ProjectManagmentSystem.Models;

public partial class ProjectManagmentSystemContext : DbContext
{
    public ProjectManagmentSystemContext(DbContextOptions<ProjectManagmentSystemContext> options)
        : base(options)
    {
    }

    public virtual DbSet<EmployeesAsignedToTask> EmployeesAsignedToTasks { get; set; }

    public virtual DbSet<Task> Tasks { get; set; }

    public virtual DbSet<TasksForProject> TasksForProjects { get; set; }
    public virtual DbSet<Employee> Employees { get; set; }
    public virtual DbSet<Project> Projects { get; set; }
    public virtual DbSet<ProjectForEachPerson> ProjectForEachPerson { get; set; }
    public virtual DbSet<Role> Roles { get; set; }
    public virtual DbSet<RoleForEachPerson> RoleForEachPerson { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }




    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Project>()
    .Property(e => e.Id)
    .HasColumnName("ProjectId");


        modelBuilder.Entity<ProjectForEachPerson>()
    .HasOne(pfp => pfp.Project)
    .WithMany(p => p.ProjectForEachPeople)
    .HasForeignKey(pfp => pfp.ProjectId)
    .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProjectForEachPerson>()
            .HasOne(pfp => pfp.Employee)
            .WithMany(e => e.ProjectForEachPersons)
            .HasForeignKey(pfp => pfp.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<EmployeesAsignedToTask>(entity =>
        {
            modelBuilder.Entity<Employee>().ToTable("Employee");
            base.OnModelCreating(modelBuilder);
            entity.HasKey(e => new { e.TaskId, e.EmployeeId }).HasName("PK__Employee__7BC44D407B050748");

            entity.ToTable("EmployeesAsignedToTask");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");

            entity.HasOne(d => d.Task).WithMany(p => p.EmployeesAsignedToTasks)
                .HasForeignKey(d => d.TaskId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Employees__TaskI__73BA3083");
        });

        modelBuilder.Entity<Task>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("(newid())");
            entity.Property(e => e.TaskName).HasColumnName("TaskName");
        });


        modelBuilder.Entity<TasksForProject>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.ProjectId }).HasName("PK__TasksFor__257243D0A3508CF8");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}


