using Crm.Core.Enums;

namespace Crm.Core.Models
{
    /// <summary>
    /// Tương tác qua email.
    /// </summary>
    // OOP: Kế thừa – EmailInteraction là một Interaction
    public class EmailInteraction : Interaction
    {
        /// <summary>Tiêu đề email.</summary>
        public string Subject { get; set; } = "";

        /// <summary>Dùng cho JSON.</summary>
        public EmailInteraction()
        {
        }

        /// <summary>Tạo email mới.</summary>
        public EmailInteraction(int ticketId, int agentId, string content, string subject)
            : base(ticketId, agentId, content)
        {
            Subject = (subject ?? "").Trim();
        }

        /// <summary>Kênh: email.</summary>
        public override InteractionChannel Channel => InteractionChannel.Email;

        /// <summary>Tóm tắt kèm tiêu đề.</summary>
        // OOP: Đa hình
        public override string Summary()
        {
            return base.Summary() + $" | Tiêu đề: {Subject}";
        }
    }
}
