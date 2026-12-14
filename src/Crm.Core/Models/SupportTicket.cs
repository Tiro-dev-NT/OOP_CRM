using System.Text.Json.Serialization;
using Crm.Core.Enums;
using Crm.Core.Events;
using Crm.Core.Exceptions;

namespace Crm.Core.Models
{
    /// <summary>
    /// Ticket hỗ trợ: một yêu cầu của khách, đi qua các trạng thái Open → InProgress → Resolved → Closed.
    /// </summary>
    public class SupportTicket : IEntity, IComparable<SupportTicket>
    {
        private string _title = "";

        /// <summary>Mã định danh.</summary>
        public int Id { get; set; }

        /// <summary>Tiêu đề, không được rỗng.</summary>
        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ValidationException("Tiêu đề ticket không được để trống");
                }
                _title = value.Trim();
            }
        }

        /// <summary>Mô tả chi tiết.</summary>
        public string Description { get; set; } = "";

        /// <summary>Khách hàng tạo ticket.</summary>
        public int CustomerId { get; set; }

        /// <summary>Mức ưu tiên.</summary>
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;

        /// <summary>Thời điểm tạo.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // OOP: Đóng gói – 4 thuộc tính dưới chỉ đổi qua các phương thức AssignTo/StartProgress/Resolve/Close/Reopen.
        // [JsonInclude] cho phép JSON ghi/đọc dù setter là private.

        /// <summary>Nhân viên phụ trách; null nếu chưa phân công.</summary>
        [JsonInclude]
        public int? AssignedAgentId { get; private set; }

        /// <summary>Trạng thái hiện tại.</summary>
        [JsonInclude]
        public TicketState State { get; private set; } = TicketState.Open;

        /// <summary>Thời điểm giải quyết; null nếu chưa giải quyết.</summary>
        [JsonInclude]
        public DateTime? ResolvedAt { get; private set; }

        /// <summary>Ghi chú cách giải quyết.</summary>
        [JsonInclude]
        public string ResolutionNote { get; private set; } = "";

        /// <summary>Lịch sử tương tác. Không lưu JSON, dựng lại từ danh sách Interaction khi nạp.</summary>
        // OOP: Cấu thành – lịch sử sinh ra cùng ticket và thuộc về ticket
        [JsonIgnore]
        public InteractionHistory History { get; } = new();

        /// <summary>Phát ra mỗi khi đổi trạng thái thành công.</summary>
        // OOP: Sự kiện (Observer) – ticket là publisher, không cần biết ai đang nghe
        public event EventHandler<TicketStateChangedEventArgs>? StateChanged;

        /// <summary>Dùng cho JSON.</summary>
        public SupportTicket()
        {
        }

        /// <summary>Tạo ticket mới: luôn Open và chưa phân công (luật R3).</summary>
        public SupportTicket(string title, string description, int customerId, TicketPriority priority)
        {
            Title = title;
            Description = (description ?? "").Trim();
            CustomerId = customerId;
            Priority = priority;
        }

        /// <summary>Ticket còn mở (chưa Closed).</summary>
        [JsonIgnore]
        public bool IsOpen => State != TicketState.Closed;

        /// <summary>Giao cho nhân viên; chỉ khi Open hoặc InProgress (luật R5).</summary>
        public void AssignTo(int agentId)
        {
            if (State != TicketState.Open && State != TicketState.InProgress)
            {
                throw new InvalidStateTransitionException(
                    $"Chỉ phân công được ticket Open hoặc InProgress, ticket #{Id} đang {State}");
            }
            AssignedAgentId = agentId;
        }

        /// <summary>Open → InProgress; cần đã có người phụ trách (luật R9).</summary>
        public void StartProgress()
        {
            EnsureTransition(TicketState.Open, TicketState.InProgress);
            if (AssignedAgentId == null)
            {
                throw new InvalidStateTransitionException(
                    $"Ticket #{Id} chưa được phân công, chưa thể bắt đầu xử lý");
            }
            ChangeState(TicketState.InProgress);
        }

        /// <summary>InProgress → Resolved; bắt buộc có ghi chú, ghi lại ResolvedAt (luật R10).</summary>
        public void Resolve(string note)
        {
            EnsureTransition(TicketState.InProgress, TicketState.Resolved);
            if (string.IsNullOrWhiteSpace(note))
            {
                throw new ValidationException("Giải quyết ticket phải có ghi chú");
            }
            ResolutionNote = note.Trim();
            ResolvedAt = DateTime.Now;
            ChangeState(TicketState.Resolved);
        }

        /// <summary>Resolved → Closed. Closed là trạng thái cuối.</summary>
        public void Close()
        {
            EnsureTransition(TicketState.Resolved, TicketState.Closed);
            ChangeState(TicketState.Closed);
        }

        /// <summary>Mở lại: Resolved → InProgress, xóa ResolvedAt và ResolutionNote (luật R10).</summary>
        public void Reopen()
        {
            EnsureTransition(TicketState.Resolved, TicketState.InProgress);
            ResolvedAt = null;
            ResolutionNote = "";
            ChangeState(TicketState.InProgress);
        }

        /// <summary>Ưu tiên cao đứng trước; cùng ưu tiên thì tạo trước đứng trước (luật R16).</summary>
        // OOP: Interface – IComparable<T> cho phép List.Sort / OrderBy dùng thứ tự riêng của ticket
        public int CompareTo(SupportTicket? other)
        {
            if (other == null)
            {
                return 1;
            }
            int byPriority = other.Priority.CompareTo(Priority);   // đảo chiều: cao trước
            if (byPriority != 0)
            {
                return byPriority;
            }
            int byTime = CreatedAt.CompareTo(other.CreatedAt);
            return byTime != 0 ? byTime : Id.CompareTo(other.Id);
        }

        /// <summary>Ví dụ: "#4 [High] Không đăng nhập được – InProgress".</summary>
        public override string ToString()
        {
            return $"#{Id} [{Priority}] {Title} – {State}";
        }

        /// <summary>
        /// Đổi trạng thái theo bảng luật R8 rồi phát sự kiện StateChanged.
        /// </summary>
        private void ChangeState(TicketState to)
        {
            if (!IsAllowed(State, to))
            {
                throw new InvalidStateTransitionException($"Không thể chuyển từ {State} sang {to}");
            }
            TicketState old = State;
            State = to;
            // OOP: Observer – báo cho mọi subscriber; ?. để không lỗi khi chưa ai đăng ký
            StateChanged?.Invoke(this, new TicketStateChangedEventArgs(Id, old, to));
        }

        /// <summary>Bảng luật R8: chỉ 4 chuyển trạng thái hợp lệ.</summary>
        private static bool IsAllowed(TicketState from, TicketState to)
        {
            return (from, to) switch
            {
                (TicketState.Open, TicketState.InProgress) => true,
                (TicketState.InProgress, TicketState.Resolved) => true,
                (TicketState.Resolved, TicketState.Closed) => true,
                (TicketState.Resolved, TicketState.InProgress) => true,
                _ => false
            };
        }

        /// <summary>
        /// Kiểm tra trước khi đổi bất cứ dữ liệu nào: ticket phải đang ở đúng trạng thái nguồn.
        /// Nhờ vậy StartProgress không dùng được để "mở lại", Reopen không dùng được khi đang Open.
        /// </summary>
        private void EnsureTransition(TicketState expectedFrom, TicketState to)
        {
            if (State != expectedFrom || !IsAllowed(State, to))
            {
                throw new InvalidStateTransitionException($"Không thể chuyển từ {State} sang {to}");
            }
        }
    }
}
