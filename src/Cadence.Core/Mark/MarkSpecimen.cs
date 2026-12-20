using System;
using System.Collections.Generic;

namespace Cadence.Core.Mark
{
    /// <summary>
    /// Sample marks for testing and preview.
    /// </summary>
    public static class MarkSpecimen
    {
        /// <summary>
        /// Generate sample marks.
        /// </summary>
        public static List<MarkForm> GenerateSampleMarks()
        {
            return new List<MarkForm>
            {
                new MarkForm
                {
                    Id = "mark-1",
                    Content = "Important finding about race condition",
                    Type = MarkType.Highlight,
                    CreatedAt = DateTime.UtcNow.AddHours(-2)
                },
                new MarkForm
                {
                    Id = "mark-2",
                    Content = "Architecture review document",
                    Type = MarkType.Bookmark,
                    CreatedAt = DateTime.UtcNow.AddHours(-1)
                },
                new MarkForm
                {
                    Id = "mark-3",
                    Content = "Need to follow up with team",
                    Type = MarkType.Note,
                    CreatedAt = DateTime.UtcNow.AddMinutes(-30)
                },
                new MarkForm
                {
                    Id = "mark-4",
                    Content = "performance",
                    Type = MarkType.Tag,
                    CreatedAt = DateTime.UtcNow.AddMinutes(-15)
                }
            };
        }

        /// <summary>
        /// Generate a single sample mark.
        /// </summary>
        public static MarkForm GenerateSampleMark()
        {
            return new MarkForm
            {
                Id = "mark-sample",
                Content = "Sample mark content",
                Type = MarkType.Highlight,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}