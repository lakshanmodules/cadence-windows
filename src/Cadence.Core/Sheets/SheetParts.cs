using System;
using System.Collections.Generic;

namespace Cadence.Core.Sheets
{
    /// <summary>
    /// Shared sheet components: headers, footers, sections.
    /// </summary>
    public static class SheetParts
    {
        /// <summary>
        /// Create a sheet header.
        /// </summary>
        public static SheetHeader CreateHeader(string title, string subtitle = "")
        {
            return new SheetHeader
            {
                Title = title,
                Subtitle = subtitle
            };
        }

        /// <summary>
        /// Create a sheet footer with action buttons.
        /// </summary>
        public static SheetFooter CreateFooter(params string[] actions)
        {
            return new SheetFooter
            {
                Actions = new List<string>(actions)
            };
        }

        /// <summary>
        /// Create a sheet section.
        /// </summary>
        public static SheetSection CreateSection(string title, IEnumerable<string> items)
        {
            return new SheetSection
            {
                Title = title,
                Items = new List<string>(items)
            };
        }
    }

    public class SheetHeader
    {
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
    }

    public class SheetFooter
    {
        public List<string> Actions { get; set; } = new();
    }

    public class SheetSection
    {
        public string Title { get; set; } = string.Empty;
        public List<string> Items { get; set; } = new();
    }
}