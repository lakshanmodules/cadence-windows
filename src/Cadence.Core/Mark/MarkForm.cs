using System;
using System.Collections.Generic;

namespace Cadence.Core.Mark
{
    /// <summary>
    /// Form for creating and editing marks.
    /// </summary>
    public class MarkForm
    {
        public string Id { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public MarkType Type { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public MarkForm()
        {
            Id = Guid.NewGuid().ToString();
            CreatedAt = DateTime.UtcNow;
        }

        public void UpdateContent(string newContent)
        {
            Content = newContent;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateType(MarkType newType)
        {
            Type = newType;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public enum MarkType
    {
        Highlight,
        Bookmark,
        Note,
        Tag
    }
}