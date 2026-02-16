using CalorieTracker.Business;
using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.EntityFrameworkCore;
using CalorieTracker.Data.Context;
using System.Globalization;

namespace CalorieTracker.WinForms;


public partial class UcDashboard : UserControl
{
    private ActivityService? _service;
    private const double DAILY_GOAL = 1000;

    public UcDashboard()
    {
        InitializeComponent();
        this.Dock = DockStyle.Fill;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        FrmMain.UserChanged += HandleUserChanged;

        PrepareGrids();
        LoadDashboard();
    }

    private void HandleUserChanged()
    {
        LoadDashboard();
    }

    private void PrepareGrids()
    {

        dgvLast7Days.ReadOnly = true;
        dgvLast7Days.AllowUserToAddRows = false;
        dgvLast7Days.AllowUserToDeleteRows = false;
        dgvLast7Days.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvLast7Days.SelectionMode = DataGridViewSelectionMode.FullRowSelect;


        dgvRecentLogs.ReadOnly = true;
        dgvRecentLogs.AllowUserToAddRows = false;
        dgvRecentLogs.AllowUserToDeleteRows = false;
        dgvRecentLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvRecentLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        pbDailyGoal.Maximum = 100;
    }

    private void LoadDashboard()
    {
        int userId = FrmMain.CurrentUserId;

        if (userId == 0)
        {
            lblTodayCalories.Text = "Bugün: 0 kcal";
            lblWeekCalories.Text = "Son 7 Gün: 0 kcal";
            lblGoalText.Text = $"0/{DAILY_GOAL:0} kcal (%0)";
            pbDailyGoal.Value = 0;

            dgvLast7Days.DataSource = null;
            dgvRecentLogs.DataSource = null;
            return;
        }

        using var context = DbContextFactory.Create();


        var service = new ActivityService(context);


        double today = service.GetTodayCalories(userId);
        double week = service.GetLast7DaysCalories(userId);

        lblTodayCalories.Text = $"Bugün: {Math.Round(today)} kcal";
        lblWeekCalories.Text = $"Son 7 Gün: {Math.Round(week)} kcal";


        int pct = (int)Math.Min(100, Math.Round((today / DAILY_GOAL) * 100));
        pct = Math.Max(0, Math.Min(100, pct));
        pbDailyGoal.Value = pct;
        lblGoalText.Text = $"{Math.Round(today)}/{DAILY_GOAL:0} kcal (%{pct})";


        var daily = service.GetLast7DaysDaily(userId)
            .Select(x => new
            {
                Tarih = x.Date.ToString("dd.MM"),
                Kalori = Math.Round(x.Calories)
            })
            .ToList();

        dgvLast7Days.DataSource = daily;

        var recent = service.GetRecentLogs(userId, 5)
            .Select(x => new
            {
                Tarih = x.Date.ToString("dd.MM.yyyy"),
                Aktivite = x.ActivityName,
                Sure = x.DurationMinutes,
                Kalori = Math.Round(x.Calories)
            })
            .ToList();

        dgvRecentLogs.DataSource = recent;
        FillCharts(context, userId);
    }

    private void lblTodayCalories_Click(object sender, EventArgs e)
    {

    }

    private void TodayCalorieChart_Click(object sender, EventArgs e)
    {

    }

    private void FillCharts(AppDbContext context, int userId)
    {
        FillTodayChart(context, userId);
        FillWeekChart(context, userId);
    }

    private void FillTodayChart(AppDbContext context, int userId)
    {
        var start = DateTime.Today;
        var end = start.AddDays(1);

        double weight = context.Users
            .Where(u => u.UserId == userId)
            .Select(u => (double)u.WeightKg)
            .FirstOrDefault();

        var data = context.ActivityLogs
            .AsNoTracking()
            .Include(x => x.ActivityType)
            .Where(x => x.UserId == userId &&
                        x.ActivityDate >= start &&
                        x.ActivityDate < end)
            .GroupBy(x => x.ActivityType.Name)
            .Select(g => new
            {
                Name = g.Key,
                Calories = g.Sum(x => (double)x.ActivityType.Met * weight * x.DurationMinutes / 60.0)
            })
            .OrderByDescending(x => x.Calories)
            .ToList();

        ApplyChartStyle(chartToday);

        if (data.Count == 0)
        {
            ShowNoData(chartToday, "Bugün aktivite yok");
            return;
        }

        var s = new Series("Kalori")
        {
            ChartType = SeriesChartType.Column,
            IsValueShownAsLabel = true,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            LabelFormat = "0"
        };

        // daha modern bar görünümü
        s["PointWidth"] = "0.45";
        // istersen kapat: daha düz bar
        s["DrawingStyle"] = "Cylinder";

        foreach (var item in data)
        {
            var val = Math.Round(item.Calories);
            int pIndex = s.Points.AddXY(item.Name, val);
            s.Points[pIndex].LabelForeColor = Color.DimGray;
        }

        chartToday.Series.Add(s);

        var area = chartToday.ChartAreas[0];
        area.AxisX.LabelStyle.Enabled = true;
        area.AxisY.LabelStyle.Enabled = true;
        area.RecalculateAxesScale();
    }


    private void FillWeekChart(AppDbContext context, int userId)
    {
        var today = DateTime.Today;
        var start = today.AddDays(-6);
        var end = today.AddDays(1);

        double weight = context.Users
            .Where(u => u.UserId == userId)
            .Select(u => (double)u.WeightKg)
            .FirstOrDefault();

        // DB'den son 7 gün günlük toplam kalori
        var raw = context.ActivityLogs
            .AsNoTracking()
            .Include(x => x.ActivityType)
            .Where(x => x.UserId == userId &&
                        x.ActivityDate >= start &&
                        x.ActivityDate < end)
            .GroupBy(x => x.ActivityDate.Date)
            .Select(g => new
            {
                Date = g.Key,
                Calories = g.Sum(x => (double)x.ActivityType.Met * weight * x.DurationMinutes / 60.0)
            })
            .ToDictionary(x => x.Date, x => x.Calories);

        // 7 günü eksiksiz üret
        var days = Enumerable.Range(0, 7)
            .Select(i =>
            {
                var d = start.AddDays(i).Date;
                raw.TryGetValue(d, out double cal);
                return new { Date = d, Calories = cal };
            })
            .ToList();

        ApplyChartStyle(chartWeek);

        if (!days.Any(x => x.Calories > 0))
        {
            ShowNoData(chartWeek, "Son 7 günde aktivite yok");
            return;
        }

        chartWeek.Series.Clear();

        var tr = new CultureInfo("tr-TR");

        var s = new Series("Kalori")
        {
            ChartType = SeriesChartType.Column,
            IsValueShownAsLabel = false,
            XValueType = ChartValueType.Int32,   // ✅ kritik
            YValueType = ChartValueType.Double   // ✅ kritik
        };

        s["PointWidth"] = "0.55";

        // ✅ X'i 1..7 indeks yap, label'ı ayrı ver
        for (int i = 0; i < days.Count; i++)
        {
            var day = days[i];
            double y = Math.Round(day.Calories);

            var p = s.Points.AddXY(i + 1, y);
            s.Points[p].AxisLabel = day.Date.ToString("ddd", tr); // Pzt, Sal, Çar...
                                                                  // istersen daha net: "ddd dd.MM"
                                                                  // s.Points[p].AxisLabel = day.Date.ToString("ddd dd.MM", tr);
        }

        chartWeek.Series.Add(s);

        var area = chartWeek.ChartAreas[0];
        area.AxisX.Interval = 1;
        area.AxisX.LabelStyle.Angle = 0;
        area.AxisY.Minimum = 0;

        var max = days.Max(x => x.Calories);
        area.AxisY.Maximum = Math.Ceiling(max * 1.15);

        area.RecalculateAxesScale();
    }






    private void ApplyChartStyle(System.Windows.Forms.DataVisualization.Charting.Chart chart)
    {
        chart.Series.Clear();
        chart.Titles.Clear();
        chart.Legends.Clear();
        chart.Annotations.Clear();

        var area = chart.ChartAreas[0];

        // Temiz görünüm
        chart.BackColor = Color.Transparent;
        area.BackColor = Color.Transparent;
        area.BorderWidth = 0;

        area.AxisY.Minimum = 0;
        area.AxisX.Interval = 1;

        // Gridleri sadeleştir
        area.AxisX.MajorGrid.Enabled = false;
        area.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
        area.AxisY.MajorGrid.LineColor = Color.Gainsboro;

        // Axis çizgilerini yumuşat
        area.AxisX.LineColor = Color.LightGray;
        area.AxisY.LineColor = Color.LightGray;

        area.AxisX.MajorTickMark.Enabled = false;
        area.AxisY.MajorTickMark.Enabled = false;

        // Yazılar
        area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8);
        area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8);

        area.AxisX.LabelStyle.Angle = -35;
        area.AxisX.LabelStyle.IsStaggered = false;

        // Kenar boşluğu (bar chart daha güzel durur)
        area.AxisX.IsMarginVisible = true;
    }


    private void ShowNoData(Chart chart, string message = "Veri yok")
    {
        ApplyChartStyle(chart);

        // Var olan annotationları temizle
        chart.Annotations.Clear();

        var text = new TextAnnotation
        {
            Text = message,
            ForeColor = Color.Gray,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            AnchorAlignment = ContentAlignment.MiddleCenter,
            X = 50,
            Y = 50,
            Width = 100,
            Height = 30,
            AxisX = chart.ChartAreas[0].AxisX,
            AxisY = chart.ChartAreas[0].AxisY
        };

        // Chart yüzdesel konumlama
        text.Alignment = ContentAlignment.MiddleCenter;
        text.ClipToChartArea = chart.ChartAreas[0].Name;

        chart.Annotations.Add(text);
    }

}

