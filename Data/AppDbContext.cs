using Internet_1.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Internet_1.Data;

/// <summary>
/// IdentityDbContext; kullanıcı ve rol tablolarını (AspNetUsers, AspNetRoles,
/// AspNetUserRoles ...) kendisi ekler. Users ve Roles DbSet'leri de ondan gelir.
/// </summary>
public class AppDbContext : IdentityDbContext<User, IdentityRole<int>, int>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Survey> Surveys => Set<Survey>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<QuestionOption> QuestionOptions => Set<QuestionOption>();
    public DbSet<SurveyResponse> SurveyResponses => Set<SurveyResponse>();
    public DbSet<Answer> Answers => Set<Answer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Identity tablolarının yapılandırması (mutlaka ilk satırda çağrılmalı)
        base.OnModelCreating(modelBuilder);

        // ---- Category ----
        modelBuilder.Entity<Category>(e =>
        {
            e.HasIndex(c => c.Name).IsUnique();
        });

        // ---- Survey ----
        modelBuilder.Entity<Survey>(e =>
        {
            e.HasOne(s => s.Category)
             .WithMany(c => c.Surveys)
             .HasForeignKey(s => s.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);   // Anketi olan kategori silinemez

            e.HasOne(s => s.User)
             .WithMany(u => u.Surveys)
             .HasForeignKey(s => s.UserId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ---- Question ----
        modelBuilder.Entity<Question>(e =>
        {
            e.HasOne(q => q.Survey)
             .WithMany(s => s.Questions)
             .HasForeignKey(q => q.SurveyId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ---- QuestionOption ----
        modelBuilder.Entity<QuestionOption>(e =>
        {
            e.HasOne(o => o.Question)
             .WithMany(q => q.Options)
             .HasForeignKey(o => o.QuestionId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ---- SurveyResponse ----
        modelBuilder.Entity<SurveyResponse>(e =>
        {
            e.HasOne(r => r.Survey)
             .WithMany(s => s.Responses)
             .HasForeignKey(r => r.SurveyId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(r => r.User)
             .WithMany(u => u.Responses)
             .HasForeignKey(r => r.UserId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        // ---- Answer ----
        // SQL Server'da "multiple cascade paths" hatasını önlemek için
        // soru/şık ilişkileri Restrict; silme işlemleri repository'de sırayla yapılır.
        modelBuilder.Entity<Answer>(e =>
        {
            e.HasOne(a => a.SurveyResponse)
             .WithMany(r => r.Answers)
             .HasForeignKey(a => a.SurveyResponseId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(a => a.Question)
             .WithMany(q => q.Answers)
             .HasForeignKey(a => a.QuestionId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(a => a.QuestionOption)
             .WithMany(o => o.Answers)
             .HasForeignKey(a => a.QuestionOptionId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ---- Başlangıç kategorileri (HasData ile migration'a gömülür) ----
        var seedDate = new DateTime(2026, 1, 1);
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Eğitim", Description = "Okul, ders ve öğrenci anketleri", IsActive = true, CreatedAt = seedDate },
            new Category { Id = 2, Name = "Müşteri Memnuniyeti", Description = "Ürün ve hizmet değerlendirmeleri", IsActive = true, CreatedAt = seedDate },
            new Category { Id = 3, Name = "İnsan Kaynakları", Description = "Çalışan bağlılığı ve iş ortamı", IsActive = true, CreatedAt = seedDate },
            new Category { Id = 4, Name = "Etkinlik", Description = "Etkinlik geri bildirimleri", IsActive = true, CreatedAt = seedDate },
            new Category { Id = 5, Name = "Genel", Description = "Diğer konular", IsActive = true, CreatedAt = seedDate }
        );
    }
}
