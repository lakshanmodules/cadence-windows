using System;
using System.Collections.Generic;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.App.Insights
{
    /// <summary>
    /// Sample insights data for testing and preview.
    /// </summary>
    public static class InsightsSpecimens
    {
        /// <summary>
        /// Generate sample plan completion data.
        /// </summary>
        public static List<PlanCompletionPoint> GeneratePlanCompletionData()
        {
            var points = new List<PlanCompletionPoint>();
            var today = DateOnly.FromDateTime(DateTime.Now);

            // Last 14 days
            for (int i = 13; i >= 0; i--)
            {
                var day = today.AddDays(-i);
                
                // Simulate varying completion rates
                var completion = i switch
                {
                    0 => 100,  // Today: 100%
                    1 => 80,   // Yesterday: 80%
                    2 => 60,   // 2 days ago: 60%
                    3 => 90,   // 3 days ago: 90%
                    4 => 75,   // 4 days ago: 75%
                    5 => 85,   // 5 days ago: 85%
                    6 => 70,   // 6 days ago: 70%
                    7 => 95,   // 7 days ago: 95%
                    8 => 65,   // 8 days ago: 65%
                    9 => 88,   // 9 days ago: 88%
                    10 => 72,  // 10 days ago: 72%
                    11 => 92,  // 11 days ago: 92%
                    12 => 78,  // 12 days ago: 78%
                    13 => 82,  // 13 days ago: 82%
                    _ => 75
                };

                points.Add(new PlanCompletionPoint
                {
                    Date = day,
                    CompletionPercent = completion
                });
            }

            return points;
        }

        /// <summary>
        /// Generate sample day length data.
        /// </summary>
        public static List<DayLengthPoint> GenerateDayLengthData()
        {
            var points = new List<DayLengthPoint>();
            var today = DateOnly.FromDateTime(DateTime.Now);

            // Last 14 days
            for (int i = 13; i >= 0; i--)
            {
                var day = today.AddDays(-i);
                
                // Simulate varying day lengths
                var hours = i switch
                {
                    0 => 7,   // Today: 7h
                    1 => 8,   // Yesterday: 8h
                    2 => 6,   // 2 days ago: 6h
                    3 => 9,   // 3 days ago: 9h
                    4 => 7,   // 4 days ago: 7h
                    5 => 8,   // 5 days ago: 8h
                    6 => 6,   // 6 days ago: 6h
                    7 => 10,  // 7 days ago: 10h
                    8 => 7,   // 8 days ago: 7h
                    9 => 8,   // 9 days ago: 8h
                    10 => 6,  // 10 days ago: 6h
                    11 => 9,  // 11 days ago: 9h
                    12 => 7,  // 12 days ago: 7h
                    13 => 8,  // 13 days ago: 8h
                    _ => 7
                };

                points.Add(new DayLengthPoint
                {
                    Date = day,
                    Hours = hours
                });
            }

            return points;
        }

        /// <summary>
        /// Generate sample family distribution data.
        /// </summary>
        public static List<FamilyDistribution> GenerateFamilyDistributionData()
        {
            return new List<FamilyDistribution>
            {
                new FamilyDistribution { Family = "Delivery", Count = 45, Percent = 35 },
                new FamilyDistribution { Family = "Reviews", Count = 32, Percent = 25 },
                new FamilyDistribution { Family = "Meetings", Count = 28, Percent = 22 },
                new FamilyDistribution { Family = "Found", Count = 18, Percent = 14 },
                new FamilyDistribution { Family = "Other", Count = 5, Percent = 4 },
            };
        }

        /// <summary>
        /// Generate sample streak data.
        /// </summary>
        public static int GenerateStreakData()
        {
            // Simulate a 14-day streak
            return 14;
        }

        /// <summary>
        /// Generate sample milestone data.
        /// </summary>
        public static List<Milestone> GenerateMilestoneData()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            return new List<Milestone>
            {
                new Milestone
                {
                    Title = "10-day streak",
                    Description = "Logged something for 10 consecutive days",
                    Achieved = true,
                    AchievedDate = today.AddDays(-10)
                },
                new Milestone
                {
                    Title = "50 tasks resolved",
                    Description = "Resolved 50 planned tasks",
                    Achieved = true,
                    AchievedDate = today.AddDays(-5)
                },
                new Milestone
                {
                    Title = "30-day streak",
                    Description = "Logged something for 30 consecutive days",
                    Achieved = false,
                    TargetDate = today.AddDays(16)
                },
                new Milestone
                {
                    Title = "100 tasks resolved",
                    Description = "Resolved 100 planned tasks",
                    Achieved = false,
                    TargetDate = today.AddDays(30)
                },
            };
        }
    }

    public class Milestone
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool Achieved { get; set; }
        public DateOnly? AchievedDate { get; set; }
        public DateOnly? TargetDate { get; set; }
    }
}