using System;
using System.Collections.Generic;
using System.Linq;
using Cadence.Core.Backup;
using Cadence.Core.Ledger;
using Cadence.Core.Store;

namespace Cadence.Core.Housekeeping
{
    /// <summary>
    /// Housekeeping status: tracks maintenance tasks and system health.
    /// </summary>
    public class HousekeepingStatus
    {
        private readonly Store _store;
        private readonly Backups _backups;

        public HousekeepingStatus(Store store, Backups backups)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _backups = backups ?? throw new ArgumentNullException(nameof(backups));
        }

        public bool IsBackupCurrent => _backups.GetLastBackupDate()?.Date == DateTime.Today;
        public int DaysSinceLastBackup => _backups.GetDaysSinceLastBackup();
        public bool NeedsVacuum => _store.NeedsVacuum();
        public int LedgerEventCount => _store.GetEventCount();

        public List<HousekeepingTask> GetTasks()
        {
            var tasks = new List<HousekeepingTask>();

            // Backup task
            tasks.Add(new HousekeepingTask
            {
                Name = "Daily Backup",
                Description = "Create a daily backup of your ledger",
                IsCompleted = IsBackupCurrent,
                Priority = TaskPriority.High
            });

            // Vacuum task
            tasks.Add(new HousekeepingTask
            {
                Name = "Database Vacuum",
                Description = "Compact the SQLite database",
                IsCompleted = !NeedsVacuum,
                Priority = TaskPriority.Medium
            });

            // Log rotation task
            tasks.Add(new HousekeepingTask
            {
                Name = "Log Rotation",
                Description = "Rotate old log files",
                IsCompleted = true, // Simplified
                Priority = TaskPriority.Low
            });

            return tasks;
        }

        public void RunTask(string taskName)
        {
            switch (taskName)
            {
                case "Daily Backup":
                    _backups.CreateBackup();
                    break;
                case "Database Vacuum":
                    _store.Vacuum();
                    break;
            }
        }

        public void RunAll()
        {
            var tasks = GetTasks().Where(t => !t.IsCompleted);
            foreach (var task in tasks)
            {
                RunTask(task.Name);
            }
        }
    }

    public class HousekeepingTask
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public TaskPriority Priority { get; set; }
    }

    public enum TaskPriority
    {
        Low,
        Medium,
        High
    }
}