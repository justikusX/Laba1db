using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Laba1db.Models;

public partial class SchoolContext : DbContext
{
    public SchoolContext()
    {
    }

    public SchoolContext(DbContextOptions<SchoolContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Group> Groups { get; set; }

    public virtual DbSet<Lector> Lectors { get; set; }

    public virtual DbSet<Progress> Progresses { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-VPI29MR\\TEACHERPC;Initial Catalog=School;Integrated Security=True;Encrypt=False;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Group>(entity =>
        {
            entity.HasKey(e => e.CodeGroup).HasName("PK__Groups__973897732A49F3FB");

            entity.Property(e => e.CodeGroup)
                .ValueGeneratedNever()
                .HasColumnName("Code_group");
            entity.Property(e => e.NameGroup)
                .HasMaxLength(50)
                .HasColumnName("Name_group");
            entity.Property(e => e.NameSpeciality)
                .HasMaxLength(100)
                .HasColumnName("Name_speciality");
            entity.Property(e => e.NumCourse).HasColumnName("Num_course");
        });

        modelBuilder.Entity<Lector>(entity =>
        {
            entity.HasKey(e => e.CodeLector).HasName("PK__Lectors__B74CE65125A4C52E");

            entity.Property(e => e.CodeLector).HasColumnName("Code_lector");
            entity.Property(e => e.NameLector)
                .HasMaxLength(100)
                .HasColumnName("Name_lector");
            entity.Property(e => e.Science).HasMaxLength(200);
        });

        modelBuilder.Entity<Progress>(entity =>
        {
            entity.HasKey(e => new { e.CodeStud, e.CodeSubject });

            entity.ToTable("Progress");

            entity.HasIndex(e => e.CodeSubject, "IX_Progress_Code_subject");

            entity.Property(e => e.CodeStud)
                .HasMaxLength(20)
                .HasColumnName("Code_stud");
            entity.Property(e => e.CodeSubject).HasColumnName("Code_subject");
            entity.Property(e => e.CodeLector).HasColumnName("Code_lector");
            entity.Property(e => e.DateExam).HasColumnName("Date_exam");

            entity.HasOne(d => d.CodeLectorNavigation).WithMany(p => p.Progresses)
                .HasForeignKey(d => d.CodeLector)
                .HasConstraintName("FK_Progress_Lectors");

            entity.HasOne(d => d.CodeStudNavigation).WithMany(p => p.Progresses)
                .HasForeignKey(d => d.CodeStud)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Progress_Students");

            entity.HasOne(d => d.CodeSubjectNavigation).WithMany(p => p.Progresses)
                .HasForeignKey(d => d.CodeSubject)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Progress_Subjects");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.CodeStud).HasName("PK__Students__638309662E96A0A3");

            entity.HasIndex(e => e.CodeGroup, "IX_Students_Code_group");

            entity.Property(e => e.CodeStud)
                .HasMaxLength(20)
                .HasColumnName("Code_stud");
            entity.Property(e => e.CodeGroup).HasColumnName("Code_group");
            entity.Property(e => e.Lastname).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Surname).HasMaxLength(50);

            entity.HasOne(d => d.CodeGroupNavigation).WithMany(p => p.Students)
                .HasForeignKey(d => d.CodeGroup)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Students_Groups");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.CodeSubject).HasName("PK__Subjects__70863E50EEC22ECD");

            entity.Property(e => e.CodeSubject).HasColumnName("Code_subject");
            entity.Property(e => e.NameSubject)
                .HasMaxLength(100)
                .HasColumnName("Name_subject");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
