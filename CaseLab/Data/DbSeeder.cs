using CaseLab.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace CaseLab.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db, IConfiguration config)
    {
        if (!db.Products.Any())
        {
            db.Products.AddRange(
                new Product { Slug = "blush-bloom", Name = "Blush Bloom", Category = "Шарени", Price = 12.99m, Color = "Розов", Material = "Силикон", Image = "/assets/blush-bloom.svg", Description = "Розов кейс с малки цветя и нежен дизайн.", Details = "Blush Bloom е за хората, които харесват цветни, но ненатрапчиви аксесоари. Дребните цветя придават характер на калъфа. Продуктът е примерен модел от учебната колекция." },
                new Product { Slug = "lilac-dream", Name = "Lilac Dream", Category = "Пастелни", Price = 9.99m, Color = "Лилав", Material = "Силикон", Image = "/assets/lilac-dream.svg", Description = "Изчистен кейс в светлолилав цвят.", Details = "Lilac Dream е семпло предложение без надписи и шарки. Подходящ е за хора, които обичат пастелни цветове и минималистичен стил." },
                new Product { Slug = "cherry-pop", Name = "Cherry Pop", Category = "Шарени", Price = 12.99m, Color = "Розов и червен", Material = "TPU", Image = "/assets/cherry-pop.svg", Description = "Свеж модел с черешки и розова основа.", Details = "Cherry Pop комбинира мек розов фон с малки червени череши. Дизайнът е весел и лесно се съчетава с ежедневни аксесоари." },
                new Product { Slug = "cloud-nine", Name = "Cloud Nine", Category = "Пастелни", Price = 10.99m, Color = "Светлосин", Material = "Силикон", Image = "/assets/cloud-nine.svg", Description = "Нежносин кейс с бели облаци.", Details = "Cloud Nine съчетава светлосин фон с бели облаци. Подходящ е за любителите на спокойните цветове и по-игривия дизайн." },
                new Product { Slug = "crystal-clear", Name = "Crystal Clear", Category = "Изчистени", Price = 7.99m, Color = "Прозрачен", Material = "TPU", Image = "/assets/crystal-clear.svg", Description = "Прозрачен кейс без допълнителни шарки.", Details = "Crystal Clear е предназначен за хора, които искат оригиналният цвят на телефона да остане видим. Визията е максимално семпла." },
                new Product { Slug = "matcha-mood", Name = "Matcha Mood", Category = "Шарени", Price = 11.99m, Color = "Зелен", Material = "TPU", Image = "/assets/matcha-mood.svg", Description = "Зелен кейс с геометричен мотив.", Details = "Matcha Mood използва различни зелени нюанси и шарка на карета. Моделът е подходящ за хора, които предпочитат земни цветове." },
                new Product { Slug = "midnight-wave", Name = "Midnight Wave", Category = "Тъмни", Price = 12.99m, Color = "Тъмносин", Material = "Силикон", Image = "/assets/midnight-wave.svg", Description = "Тъмен кейс с абстрактни цветни вълни.", Details = "Midnight Wave съчетава тъмен фон с лилави и сини линии. Той се отличава с контрастни цветове и динамична шарка." },
                new Product { Slug = "peach-glow", Name = "Peach Glow", Category = "Пастелни", Price = 9.99m, Color = "Прасковен", Material = "Силикон", Image = "/assets/peach-glow.svg", Description = "Мек прасковен цвят с плавен преход.", Details = "Peach Glow залага на топли цветове и плавни нюанси. Подходящ е за любителите на по-нежния и ненатрапчив стил." },
                new Product { Slug = "bow-tique", Name = "Bow-tique", Category = "Шарени", Price = 12.99m, Color = "Розов", Material = "TPU", Image = "/assets/bow-tique.svg", Description = "Розов кейс с декоративни панделки.", Details = "Bow-tique е вдъхновен от популярните малки декоративни мотиви. Панделките създават романтичен и отличителен вид." },
                new Product { Slug = "daisy-days", Name = "Daisy Days", Category = "Шарени", Price = 11.99m, Color = "Жълт", Material = "Силикон", Image = "/assets/daisy-days.svg", Description = "Жълт кейс с бели маргаритки.", Details = "Daisy Days е свеж модел с цветя върху жълт фон. Може да бъде добро допълнение към пролетна или лятна визия." },
                new Product { Slug = "mocha-latte", Name = "Mocha Latte", Category = "Изчистени", Price = 10.99m, Color = "Кафяв и бежов", Material = "Силикон", Image = "/assets/mocha-latte.svg", Description = "Бежово-кафяв модел с плавни линии.", Details = "Mocha Latte използва топли кафяви и бежови тонове. Дизайнът е семпъл и подходящ за хора, които обичат неутралните цветове." },
                new Product { Slug = "starry-night", Name = "Starry Night", Category = "Тъмни", Price = 11.99m, Color = "Тъмнолилав", Material = "TPU", Image = "/assets/starry-night.svg", Description = "Тъмнолилав кейс със звезди.", Details = "Starry Night е вдъхновен от нощното небе. Малките звезди се открояват върху тъмнолилавата основа." }
            );
        }

        if (!db.Users.Any())
        {
            var hasher = new PasswordHasher<User>();

            var demo = new User
            {
                Username = "demo",
                Email = "demo@caselab.bg",
                DisplayName = "Демо потребител",
                IsAdmin = false
            };
            demo.PasswordHash = hasher.HashPassword(demo, "Case1234");

            var adminPassword = config["Seed:AdminPassword"] ?? "Admin123!";
            var admin = new User
            {
                Username = "admin",
                Email = "admin@caselab.bg",
                DisplayName = "Администратор",
                IsAdmin = true
            };
            admin.PasswordHash = hasher.HashPassword(admin, adminPassword);

            db.Users.AddRange(demo, admin);
        }

        db.SaveChanges();
    }
}
