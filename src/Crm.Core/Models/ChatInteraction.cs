using Crm.Core.Enums;
using Crm.Core.Exceptions;

namespace Crm.Core.Models
{
    /// <summary>
    /// Tương tác qua khung chat.
    /// </summary>
    // OOP: Kế thừa – ChatInteraction là một Interaction
    public class ChatInteraction : Interaction
    {
        private const int MinMessageCount = 1;

        private int _messageCount = MinMessageCount;

        /// <summary>Số tin nhắn trong phiên chat, tối thiểu 1.</summary>
        public int MessageCount
        {
            get => _messageCount;
            set
            {
                if (value < MinMessageCount)
                {
                    throw new ValidationException("Số tin nhắn phải từ 1 trở lên");
                }
                _messageCount = value;
            }
        }

        /// <summary>Dùng cho JSON.</summary>
        public ChatInteraction()
        {
        }

        /// <summary>Tạo phiên chat mới.</summary>
        public ChatInteraction(int ticketId, int agentId, string content, int messageCount)
            : base(ticketId, agentId, content)
        {
            MessageCount = messageCount;
        }

        /// <summary>Kênh: chat.</summary>
        public override InteractionChannel Channel => InteractionChannel.Chat;

        /// <summary>Tóm tắt kèm số tin nhắn.</summary>
        // OOP: Đa hình
        public override string Summary()
        {
            return base.Summary() + $" ({MessageCount} tin nhắn)";
        }
    }
}
