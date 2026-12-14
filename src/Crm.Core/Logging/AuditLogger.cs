using Crm.Core.Events;

namespace Crm.Core.Logging
{
    /// <summary>
    /// Nhật ký thay đổi dùng chung cho cả ứng dụng.
    /// </summary>
    // OOP: Singleton – constructor private, chỉ có đúng một đối tượng qua Instance
    // OOP: Observer – OnTicketStateChanged là subscriber của sự kiện đổi trạng thái
    public sealed class AuditLogger
    {
        private static readonly AuditLogger _instance = new AuditLogger();
        private readonly List<string> _entries = new();

        private AuditLogger()
        {
        }

        /// <summary>Đối tượng duy nhất.</summary>
        public static AuditLogger Instance => _instance;

        /// <summary>Các dòng log, chỉ đọc.</summary>
        public IReadOnlyList<string> Entries => _entries;

        /// <summary>Ghi một dòng "[dd/MM HH:mm:ss] message".</summary>
        public void Log(string message)
        {
            _entries.Add($"[{DateTime.Now:dd/MM HH:mm:ss}] {message}");
        }

        /// <summary>Hàm xử lý sự kiện: ghi "Ticket #4: InProgress -> Resolved".</summary>
        public void OnTicketStateChanged(object? sender, TicketStateChangedEventArgs e)
        {
            Log($"Ticket #{e.TicketId}: {e.OldState} -> {e.NewState}");
        }
    }
}
