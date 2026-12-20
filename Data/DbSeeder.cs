using Internet_1.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Internet_1.Data;

/// <summary>Program.cs'te tanımlanan başlangıç hesabı (giriş bilgisi).</summary>
public record SeedAccount(string FullName, string Email, string Password, string Role);

/// <summary>
/// Uygulama ilk açıldığında bekleyen migration'ları uygular; rolleri,
/// Program.cs'teki giriş hesaplarını ve örnek verileri oluşturur.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IEnumerable<SeedAccount> accounts)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
        var userManager = services.GetRequiredService<UserManager<User>>();

        await db.Database.MigrateAsync();

        // 1) Sistem rolleri: Admin, Moderator, User
        foreach (var role in UserRoles.SystemRoles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole<int>(role));
        }

        // 2) Program.cs'teki giriş hesapları (yoksa Identity ile oluşturulur)
        foreach (var account in accounts)
        {
            if (await userManager.FindByEmailAsync(account.Email) != null) continue;

            var user = new User
            {
                FullName = account.FullName,
                UserName = account.Email,
                Email = account.Email,
                EmailConfirmed = true,
                IsActive = true
            };

            var result = await userManager.CreateAsync(user, account.Password);   // şifreyi hash'leyerek kaydeder
            if (!result.Succeeded)
                throw new InvalidOperationException($"{account.Email} oluşturulamadı: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));

            await userManager.AddToRoleAsync(user, account.Role);
        }

        // 3) Örnek anket + örnek yanıtlar (panelde sonuçlar boş görünmesin)
        if (await db.Surveys.AnyAsync()) return;

        var member = (await userManager.GetUsersInRoleAsync(UserRoles.User)).FirstOrDefault()
                     ?? await db.Users.FirstAsync();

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
