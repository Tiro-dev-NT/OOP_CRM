using System.Text.Json.Serialization;
using Crm.Core.Enums;
using Crm.Core.Exceptions;

namespace Crm.Core.Models
{
    /// <summary>
    /// Một lần liên lạc với khách trong quá trình xử lý ticket.
    /// </summary>
    // OOP: Trừu tượng – lớp cha của 3 loại tương tác; JsonDerivedType giúp JSON nạp lại đúng lớp con
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(PhoneCallInteraction), "phone")]
    [JsonDerivedType(typeof(EmailInteraction), "email")]
    [JsonDerivedType(typeof(ChatInteraction), "chat")]
    public abstract class Interaction : IEntity
    {
        /// <summary>Mã định danh.</summary>
        public int Id { get; set; }

        /// <summary>Ticket mà tương tác thuộc về.</summary>
        public int TicketId { get; set; }

        /// <summary>Nhân viên thực hiện.</summary>
        public int AgentId { get; set; }

        /// <summary>Thời điểm ghi.</summary>
        public DateTime Timestamp { get; set; } = DateTime.Now;

        /// <summary>Nội dung tóm tắt.</summary>
        public string Content { get; set; } = "";

        /// <summary>Dùng cho JSON.</summary>
        protected Interaction()
        {
        }

        /// <summary>Tạo tương tác mới; nội dung không được rỗng.</summary>
        protected Interaction(int ticketId, int agentId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new ValidationException("Nội dung tương tác không được để trống");
            }
            TicketId = ticketId;
            AgentId = agentId;
            Content = content.Trim();
        }

        /// <summary>Kênh liên lạc; mỗi lớp con tự trả lời.</summary>
        [JsonIgnore]
        public abstract InteractionChannel Channel { get; }

        /// <summary>Ví dụ: "[13/12 23:40] Phone - Khách báo lỗi đăng nhập".</summary>
        // OOP: Đa hình – lớp con override và nối thêm phần riêng
        public virtual string Summary()
        {
            return $"[{Timestamp:dd/MM HH:mm}] {Channel} - {Content}";
        }
    }
}
