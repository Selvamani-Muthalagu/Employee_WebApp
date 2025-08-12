using System;
using System.Collections.Generic;
using EmployeeManagement_API.Entity;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement_API.Data;

public partial class EmployeeMgtContext : DbContext
{
    public EmployeeMgtContext(DbContextOptions<EmployeeMgtContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Userlogin> Userlogins { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PRIMARY");

            entity.ToTable("employees");

            entity.HasIndex(e => e.Email, "Email").IsUnique();

            entity.Property(e => e.DateOfJoining).HasColumnType("datetime");
            entity.Property(e => e.Department).HasMaxLength(50);
            entity.Property(e => e.Designation).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(15);
        });

        modelBuilder.Entity<Userlogin>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.ToTable("userlogin");

            entity.HasIndex(e => e.EmployeeId, "FK_Userlogin_Employee");

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(100);
            entity.Property(e => e.RoleName).HasMaxLength(50);
            entity.Property(e => e.UserName).HasMaxLength(20);

            entity.HasOne(d => d.Employee).WithMany(p => p.Userlogins)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_Userlogin_Employee");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
