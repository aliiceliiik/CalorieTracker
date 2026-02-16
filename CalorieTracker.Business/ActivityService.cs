using CalorieTracker.Data;
using CalorieTracker.Data.Context;
using CalorieTracker.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalorieTracker.Business;

public class ActivityService
{
    private readonly AppDbContext _context;

    public ActivityService(AppDbContext context)
    {
        _context = context;
    }

    public record DailyCaloriesDto(DateTime Date, double Calories);
    public record TopActivityDto(string Name, int Count, double Calories);
    public record RecentLogDto(DateTime Date, string ActivityName, int DurationMinutes, double Calories);

    public List<ActivityType> GetActivityTypes()
    {
        return _context.ActivityTypes
            .OrderBy(a => a.Name)
            .ToList();
    }

    private double GetUserWeight(int userId)
    {
        var w = _context.Users
            .AsNoTracking()
            .Where(u => u.UserId == userId)
            .Select(u => (double)u.WeightKg)
            .FirstOrDefault();

        return w; // user yoksa 0 döner
    }

    public void AddActivity(int userId, int activityTypeId, int durationMinutes, DateTime date)
    {
        var log = new ActivityLog
        {
            UserId = userId,
            ActivityTypeId = activityTypeId,
            DurationMinutes = durationMinutes,
            ActivityDate = date.Date
        };

        _context.ActivityLogs.Add(log);
        _context.SaveChanges();
    }

    public List<ActivityHistoryRow> GetHistory(int userId)
    {
        return _context.ActivityLogs
            .Include(x => x.ActivityType)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.ActivityDate)
            .Select(x => new ActivityHistoryRow
            {
                ActivityLogId = x.ActivityLogId,
                ActivityName = x.ActivityType.Name,
                DurationMinutes = x.DurationMinutes,
                ActivityDate = x.ActivityDate
            })
            .ToList();
    }

    public void DeleteActivity(int activityLogId)
    {
        var log = _context.ActivityLogs.Find(activityLogId);
        if (log == null) return;

        _context.ActivityLogs.Remove(log);
        _context.SaveChanges();
    }


    public double GetTodayCalories(int userId)
    {
        DateTime today = DateTime.Today;
        if (userId == 0) return 0;
        var logs = _context.ActivityLogs
            .Include(x => x.ActivityType)
            .Where(x => x.UserId == userId && x.ActivityDate == today)
            .ToList();

        double userWeight = _context.Users
            .Where(u => u.UserId == userId)
            .Select(u => u.WeightKg)
            .FirstOrDefault();

        double total = 0;

        foreach (var log in logs)
        {
            double hours = log.DurationMinutes / 60.0;
            total += log.ActivityType.Met * userWeight * hours;
        }

        return total;
    }

    public double GetLast7DaysCalories(int userId)
    {
        DateTime startDate = DateTime.Today.AddDays(-6);
        DateTime endDate = DateTime.Today;
        if (userId == 0) return 0;

        var logs = _context.ActivityLogs
            .Include(x => x.ActivityType)
            .Where(x => x.UserId == userId &&
                        x.ActivityDate >= startDate &&
                        x.ActivityDate <= endDate)
            .ToList();

        double userWeight = _context.Users
            .Where(u => u.UserId == userId)
            .Select(u => u.WeightKg)
            .FirstOrDefault();

        double total = 0;

        foreach (var log in logs)
        {
            double hours = log.DurationMinutes / 60.0;
            total += log.ActivityType.Met * userWeight * hours;
        }

        return total;
    }   

    public void AddActivityType(string name, double met)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new Exception("Aktivite adı boş olamaz.");

        var entity = new ActivityType
        {
            Name = name.Trim(),
            Met = met
        };

        _context.ActivityTypes.Add(entity);
        _context.SaveChanges();
    }

    public void UpdateActivityType(int id, string name, double met)
    {
        var entity = _context.ActivityTypes.Find(id);
        if (entity == null)
            throw new Exception("Aktivite bulunamadı.");

        if (string.IsNullOrWhiteSpace(name))
            throw new Exception("Aktivite adı boş olamaz.");

        entity.Name = name.Trim();
        entity.Met = met;

        _context.SaveChanges();
    }

    public void DeleteActivityType(int id)
    {
        var entity = _context.ActivityTypes
       .Include(x => x.ActivityLogs)
       .FirstOrDefault(x => x.ActivityTypeId == id);

        if (entity == null)
            throw new Exception("Aktivite bulunamadı.");

        if (entity.ActivityLogs != null && entity.ActivityLogs.Count > 0)
            throw new Exception("Bu aktivite türü kullanılıyor. Önce ActivityLog kayıtlarını silmelisin.");

        _context.ActivityTypes.Remove(entity);
        _context.SaveChanges();
    }

    public List<DailyCaloriesDto> GetLast7DaysDaily(int userId)
    {
        var weight = GetUserWeight(userId);
        var today = DateTime.Today;
        var start = today.AddDays(-6);

        var raw = _context.ActivityLogs
            .AsNoTracking()
            .Include(x => x.ActivityType)
            .Where(x => x.UserId == userId &&
                        x.ActivityDate.Date >= start &&
                        x.ActivityDate.Date <= today)
            .GroupBy(x => x.ActivityDate.Date)
            .Select(g => new
            {
                Date = g.Key,
                Calories = g.Sum(x => x.ActivityType.Met * weight * x.DurationMinutes / 60.0)
            })
            .ToList();

        var dict = raw.ToDictionary(x => x.Date, x => x.Calories);

        var result = new List<DailyCaloriesDto>();
        for (int i = 0; i < 7; i++)
        {
            var d = start.AddDays(i);
            dict.TryGetValue(d, out double cal);
            result.Add(new DailyCaloriesDto(d, cal));
        }

        return result;
    }


    public List<RecentLogDto> GetRecentLogs(int userId, int take = 5)
    {
        var weight = GetUserWeight(userId);

        return _context.ActivityLogs
            .AsNoTracking()
            .Include(x => x.ActivityType)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.ActivityDate)
            .ThenByDescending(x => x.ActivityLogId)
            .Take(take)
            .Select(x => new RecentLogDto(
                x.ActivityDate,
                x.ActivityType.Name,
                x.DurationMinutes,
                x.ActivityType.Met * weight * x.DurationMinutes / 60.0
            ))
            .ToList();
    }
    public class ActivityHistoryRow
    {
        public int ActivityLogId { get; set; }
        public string ActivityName { get; set; } = "";
        public int DurationMinutes { get; set; }
        public DateTime ActivityDate { get; set; }
    }
}

