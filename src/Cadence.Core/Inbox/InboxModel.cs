using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Cadence.Core.Ledger;
using Cadence.Core.Time;

namespace Cadence.Core.Inbox
{
    /// <summary>
    /// Inbox model: manages inbox UI state and refresh logic.
    /// </summary>
    public class InboxModel : INotifyPropertyChanged
    {
        private readonly InboxContent _content;
        private ObservableCollection<InboxItem> _items = new();
        private int _unreadCount;

        public InboxModel(InboxContent content)
        {
            _content = content ?? throw new ArgumentNullException(nameof(content));
        }

        public ObservableCollection<InboxItem> Items
        {
            get => _items;
            set { _items = value; OnPropertyChanged(); }
        }

        public int UnreadCount
        {
            get => _unreadCount;
            set { _unreadCount = value; OnPropertyChanged(); }
        }

        public void Start()
        {
            Refresh();
        }

        public void Stop()
        {
            // No-op in Core
        }

        public void Refresh()
        {
            var items = _content.GetInboxItems();
            Items = new ObservableCollection<InboxItem>(items);
            UnreadCount = _content.GetUnreadCount();
        }

        public void MarkAsRead(string itemId)
        {
            _content.MarkAsRead(itemId);
            Refresh();
        }

        public void Dismiss(string itemId)
        {
            _content.Dismiss(itemId);
            Refresh();
        }

        public void HandleAction(string itemId, string actionTarget)
        {
            switch (actionTarget)
            {
                case "reopen-day":
                    // Would navigate to reopen day view
                    break;
                case "insights":
                    // Would navigate to insights view
                    break;
                case "log":
                    // Would navigate to log view
                    break;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}