using Crm.Core.Enums;

namespace Crm.Core.Events
{
    /// <summary>
    /// Dữ liệu đi kèm sự kiện "ticket đổi trạng thái".
    /// </summary>
    // OOP: Sự kiện – gói thông tin gửi cho mọi subscriber
    public class TicketStateChangedEventArgs : EventArgs
    {
        /// <summary>Ticket vừa đổi trạng thái.</summary>
        public int TicketId { get; }

        /// <summary>Trạng thái cũ.</summary>
        public TicketState OldState { get; }

        /// <summary>Trạng thái mới.</summary>
        public TicketState NewState { get; }

        /// <summary>Thời điểm đổi.</summary>
        public DateTime ChangedAt { get; }

        /// <summary>Tạo dữ liệu sự kiện; ChangedAt lấy giờ hiện tại.</summary>
        public TicketStateChangedEventArgs(int ticketId, TicketState oldState, TicketState newState)
        {
            TicketId = ticketId;
            OldState = oldState;
            NewState = newState;
            ChangedAt = DateTime.Now;
        }
    }
}
