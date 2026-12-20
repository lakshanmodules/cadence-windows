using System;
using System.Collections.Generic;

namespace Cadence.Core.Mark
{
    /// <summary>
    /// Renders marks to visual representation.
    /// </summary>
    public class MarkRenderer
    {
        /// <summary>
        /// Render a mark as a simple text representation.
        /// </summary>
        public string Render(MarkForm mark)
        {
            return mark.Type switch
            {
                MarkType.Highlight => $"[HIGHLIGHT] {mark.Content}",
                MarkType.Bookmark => $"[BOOKMARK] {mark.Content}",
                MarkType.Note => $"[NOTE] {mark.Content}",
                MarkType.Tag => $"[TAG] {mark.Content}",
                _ => mark.Content
            };
        }

        /// <summary>
        /// Render multiple marks.
        /// </summary>
        public List<string> RenderAll(IEnumerable<MarkForm> marks)
        {
            var results = new List<string>();
            foreach (var mark in marks)
            {
                results.Add(Render(mark));
            }
            return results;
        }

        /// <summary>
        /// Get color for mark type.
        /// </summary>
        public string GetColor(MarkType type)
        {
            return type switch
            {
                MarkType.Highlight => "#FFD700",
                MarkType.Bookmark => "#4169E1",
                MarkType.Note => "#90EE90",
                MarkType.Tag => "#FF69B4",
                _ => "#FFFFFF"
            };
        }
    }
}