using System;
using System.Collections.Generic;
using System.Windows.Controls;
using Cadence.Core.Store;

namespace Cadence.App;

public partial class NotificationPlan : System.Windows.Controls.UserControl
{
    private readonly Store _store;

    public NotificationPlan()
    {
        InitializeComponent();
    }

    public NotificationPlan(Store store) : this()
    {
        _store = store;
    }

    public IEnumerable<Notification> GetNextSevenWorkdays()
    {
        var notifications = new List<Notification>();
        var today = DateTime.Today;
        for (int i = 0; i < 7; i++)
        {
            var day = today.AddDays(i);
            if (day.DayOfWeek != DayOfWeek.Saturday && day.DayOfWeek != DayOfWeek.Sunday)
            {
                notifications.Add(new Notification
                {
                    Type = "Reminder",
                    ScheduledTime = day
                });
            }
        }
        return notifications;
    }
}

public sealed class Notification
{
    public string Type { get; set; } = string.Empty;
    public DateTime ScheduledTime { get; set; }
}
