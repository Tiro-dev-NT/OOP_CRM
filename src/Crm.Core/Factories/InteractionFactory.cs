using Crm.Core.Enums;
using Crm.Core.Exceptions;
using Crm.Core.Models;

namespace Crm.Core.Factories
{
    /// <summary>
    /// Tạo đúng lớp con Interaction theo kênh. Bên gọi không cần biết lớp con nào.
    /// </summary>
    // OOP: Factory – gom việc chọn lớp con vào một chỗ
    public static class InteractionFactory
    {
        /// <summary>
        /// Tạo tương tác. extra: Phone = số phút, Email = tiêu đề, Chat = số tin nhắn.
        /// Số không hợp lệ thì ném ValidationException.
        /// </summary>
        public static Interaction Create(InteractionChannel channel, int ticketId, int agentId,
                                         string content, string extra)
        {
            return channel switch
            {
                InteractionChannel.Phone => new PhoneCallInteraction(ticketId, agentId, content,
                                                ParseNumber(extra, "Số phút cuộc gọi")),
                InteractionChannel.Email => new EmailInteraction(ticketId, agentId, content, extra),
                InteractionChannel.Chat => new ChatInteraction(ticketId, agentId, content,
                                                ParseNumber(extra, "Số tin nhắn")),
                _ => throw new ValidationException($"Kênh liên lạc không hợp lệ: {channel}")
            };
        }

        private static int ParseNumber(string text, string fieldName)
        {
            if (!int.TryParse((text ?? "").Trim(), out int number))
            {
                throw new ValidationException($"{fieldName} phải là số nguyên, bạn đã nhập \"{text}\"");
            }
            return number;
        }
    }
}
