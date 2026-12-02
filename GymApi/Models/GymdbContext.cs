using Microsoft.EntityFrameworkCore;
using System.Data;

namespace GymApi.Models
{
    public partial class GymdbContext : DbContext
    {
        public GymdbContext()
        {
        }

        public GymdbContext(DbContextOptions<GymdbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Lesson> Lessons { get; set; }

        public virtual DbSet<Member> Members { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Lesson>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PRIMARY");

                entity.ToTable("lessons");

                entity.Property(e => e.Name).HasMaxLength(50);
                entity.Property(e => e.RegTime)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasColumnType("timestamp");
            });

            modelBuilder.Entity<Member>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PRIMARY");

                entity.ToTable("members");

                entity.Property(e => e.Email).HasMaxLength(50);
                entity.Property(e => e.Name).HasMaxLength(50);
                entity.Property(e => e.City).HasColumnType("text");
                entity.Property(e => e.RegTime)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasColumnType("datetime");

                entity.HasMany(d => d.Lessons).WithMany(p => p.Members)
                    .UsingEntity<Dictionary<string, object>>(
                        "Memberlesson",
                        r => r.HasOne<Lesson>().WithMany()
                            .HasForeignKey("LessonId")
                            .HasConstraintName("memberlesson_ibfk_2"),
                        l => l.HasOne<Member>().WithMany()
                            .HasForeignKey("MemberId")
                            .HasConstraintName("memberlesson_ibfk_1"),
                        j =>
                        {
                            j.HasKey("MemberId", "LessonId").HasName("PRIMARY");
                            j.ToTable("memberlesson");
                            j.HasIndex(new[] { "LessonId" }, "LessonId");
                            j.HasIndex(new[] { "MemberId", "LessonId" }, "MemberId");
                        });
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
