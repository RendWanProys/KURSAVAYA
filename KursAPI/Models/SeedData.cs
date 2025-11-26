using Microsoft.EntityFrameworkCore;

namespace KursAPI.Models
{
    public static class SeedData
    {
        public static void SeedDatabase(Kursdb15Context context)
        {
            context.Database.Migrate();
            if (context.UserData.Count() == 0)
            {
                UserData user = new UserData { Email = "admin@mail.ru", PassWord = "1234" };
                user.PassWord = AuthOptions.GetHash(user.PassWord);
                context.UserData.Add(user);
                context.SaveChanges();
            }
        }
    }
}
