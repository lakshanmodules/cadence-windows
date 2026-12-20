using System;
using System.Collections.Generic;

namespace Cadence.Core.Sheets
{
    /// <summary>
    /// Sample sheets for testing and preview.
    /// </summary>
    public static class SheetSpecimens
    {
        /// <summary>
        /// Generate a sample sheet.
        /// </summary>
        public static SheetSpecimen GenerateSampleSheet()
        {
            return new SheetSpecimen
            {
                Id = "sheet-1",
                Title = "Sample Sheet",
                Description = "This is a sample sheet for testing",
                Sections = new List<SheetSection>
                {
                    new SheetSection
                    {
                        Title = "Overview",
                        Items = new List<string> { "Item 1", "Item 2", "Item 3" }
                    },
                    new SheetSection
                    {
                        Title = "Details",
                        Items = new List<string> { "Detail A", "Detail B" }
                    }
                }
            };
        }

        /// <summary>
        /// Generate multiple sample sheets.
        /// </summary>
        public static List<SheetSpecimen> GenerateSampleSheets()
        {
            return new List<SheetSpecimen>
            {
                GenerateSampleSheet(),
                new SheetSpecimen
                {
                    Id = "sheet-2",
                    Title = "Another Sheet",
                    Description = "Another sample sheet",
                    Sections = new List<SheetSection>
                    {
                        new SheetSection
                        {
                            Title = "Summary",
                            Items = new List<string> { "Summary item 1", "Summary item 2" }
                        }
                    }
                }
            };
        }
    }

    public class SheetSpecimen
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<SheetSection> Sections { get; set; } = new();
    }
}