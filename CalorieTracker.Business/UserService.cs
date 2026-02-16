using CalorieTracker.Data;
using CalorieTracker.Data.Context;
using CalorieTracker.Data.Entities;

namespace CalorieTracker.Business;

public class UserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public List<User> GetUsers()
    {
        return _context.Users
            .OrderBy(u => u.FullName)
            .ToList();
    }

    public User AddUser(string fullName, int age, double heightCm, double weightKg, string gender)
    {
        var user = new User
        {
            FullName = fullName.Trim(),
            Age = age,
            HeightCm = heightCm,
            WeightKg = weightKg,
            Gender = gender
        };

        _context.Users.Add(user);
        _context.SaveChanges();
        return user;
    }

    public void UpdateUser(int id, string fullName, int age, float heightCm, float weightKg, string gender)
    {
        var user = _context.Users.Find(id);
        if (user == null)
            throw new Exception("Kullanıcı bulunamadı.");

        user.FullName = fullName;
        user.Age = age;
        user.HeightCm = heightCm;
        user.WeightKg = weightKg;
        user.Gender = gender;

        _context.SaveChanges();
    }


    public void DeleteUser(int id)
    {
        var user = _context.Users.Find(id);
        if (user == null)
            throw new Exception("Kullanıcı bulunamadı.");

        _context.Users.Remove(user);
        _context.SaveChanges();
    }




}
