using AnketPortali.Helpers;
using AnketPortali.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AnketPortali.Data;

/// <summary>
/// Uygulama ilk açıldığında bekleyen migration'ları uygular,
/// yönetici hesabını ve örnek verileri oluşturur.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();

        // 1) Yönetici hesabı
        if (!await db.Users.AnyAsync(u => u.Role == UserRoles.Admin))
        {
            db.Users.Add(new User
            {
                FullName = "Site Yöneticisi",
                Email = "admin@anketportali.com",
                PasswordHash = PasswordHelper.Hash("Admin123!"),
                Role = UserRoles.Admin,
                IsActive = true
            });
        }

        // 2) Örnek üye
        if (!await db.Users.AnyAsync(u => u.Email == "uye@anketportali.com"))
        {
            db.Users.Add(new User
            {
                FullName = "Ayşe Yılmaz",
                Email = "uye@anketportali.com",
                PasswordHash = PasswordHelper.Hash("Uye123!"),
                Role = UserRoles.User,
                IsActive = true
            });
        }
        await db.SaveChangesAsync();

        // 3) Örnek anket + örnek yanıtlar (panelde sonuçlar boş görünmesin)
        if (await db.Surveys.AnyAsync()) return;

        var member = await db.Users.FirstAsync(u => u.Email == "uye@anketportali.com");

        var survey = new Survey
        {
            Title = "Öğrenci Memnuniyet Anketi",
            Description = "Kampüs hizmetleri hakkındaki görüşlerinizi öğrenmek istiyoruz.",
            CategoryId = 1,
            UserId = member.Id,
            IsActive = true,
            AllowAnonymous = true,
            EndDate = DateTime.Today.AddMonths(1),
            Questions = new List<Question>
            {
                new()
                {
                    Text = "Kampüs hizmetlerinden genel olarak ne kadar memnunsunuz?",
                    Type = QuestionType.SingleChoice, OrderNo = 1, IsRequired = true,
                    Options = Opts("Çok memnunum", "Memnunum", "Kararsızım", "Memnun değilim", "Hiç memnun değilim")
                },
                new()
                {
                    Text = "Hangi hizmetleri düzenli olarak kullanıyorsunuz?",
                    Type = QuestionType.MultipleChoice, OrderNo = 2, IsRequired = false,
                    Options = Opts("Yemekhane", "Kütüphane", "Spor salonu", "Servis", "Kafeterya")
                },
                new()
                {
                    Text = "Hizmetlerin iyileştirilmesi için önerileriniz nelerdir?",
                    Type = QuestionType.Text, OrderNo = 3, IsRequired = false
                }
            }
        };

        var survey2 = new Survey
        {
            Title = "Ürün Deneyimi Değerlendirmesi",
            Description = "Yeni mobil uygulamamız hakkındaki kısa anket.",
            CategoryId = 2,
            UserId = member.Id,
            IsActive = false,
            AllowAnonymous = false,
            Questions = new List<Question>
            {
                new()
                {
                    Text = "Uygulamayı bir arkadaşınıza tavsiye eder misiniz?",
                    Type = QuestionType.SingleChoice, OrderNo = 1, IsRequired = true,
                    Options = Opts("Kesinlikle evet", "Belki", "Hayır")
                }
            }
        };

        db.Surveys.AddRange(survey, survey2);
        await db.SaveChangesAsync();

        // Rastgele ama tekrarlanabilir örnek yanıtlar
        var rnd = new Random(42);
        var q1 = survey.Questions.First(q => q.OrderNo == 1);
        var q2 = survey.Questions.First(q => q.OrderNo == 2);
        var q3 = survey.Questions.First(q => q.OrderNo == 3);
        string[] suggestions =
        {
            "Yemekhane saatleri uzatılabilir.",
            "Kütüphaneye daha fazla çalışma masası eklenmeli.",
            "Servis saatleri daha sık olmalı.",
            "Spor salonu hafta sonu da açık olsun."
        };

        for (int i = 0; i < 14; i++)
        {
            var response = new SurveyResponse
            {
                SurveyId = survey.Id,
                UserId = i == 0 ? member.Id : null,
                IpAddress = $"192.168.1.{10 + i}",
                CreatedAt = DateTime.Now.AddDays(-rnd.Next(0, 7)).AddHours(-rnd.Next(0, 12))
            };

            var q1Options = q1.Options.ToList();
            response.Answers.Add(new Answer { QuestionId = q1.Id, QuestionOptionId = q1Options[rnd.Next(q1Options.Count)].Id });

            foreach (var opt in q2.Options.Where(_ => rnd.NextDouble() < 0.45))
                response.Answers.Add(new Answer { QuestionId = q2.Id, QuestionOptionId = opt.Id });

            if (i % 3 == 0)
                response.Answers.Add(new Answer { QuestionId = q3.Id, TextValue = suggestions[rnd.Next(suggestions.Length)] });

            db.SurveyResponses.Add(response);
        }

        await db.SaveChangesAsync();
    }

    private static List<QuestionOption> Opts(params string[] texts) =>
        texts.Select((t, i) => new QuestionOption { Text = t, OrderNo = i + 1 }).ToList();
}
