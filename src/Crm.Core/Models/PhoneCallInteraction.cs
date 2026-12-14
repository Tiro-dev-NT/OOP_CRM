using Crm.Core.Enums;
using Crm.Core.Exceptions;

namespace Crm.Core.Models
{
    /// <summary>
    /// Tương tác qua cuộc gọi điện thoại.
    /// </summary>
    // OOP: Kế thừa – PhoneCallInteraction là một Interaction
    public class PhoneCallInteraction : Interaction
    {
        private int _durationMinutes;

        /// <summary>Thời lượng cuộc gọi (phút), không âm.</summary>
        public int DurationMinutes
        {
            get => _durationMinutes;
            set
            {
                if (value < 0)
                {
                    throw new ValidationException("Số phút cuộc gọi không được âm");
                }
                _durationMinutes = value;
            }
        }

        /// <summary>Dùng cho JSON.</summary>
        public PhoneCallInteraction()
        {
        }

        /// <summary>Tạo cuộc gọi mới.</summary>
        public PhoneCallInteraction(int ticketId, int agentId, string content, int durationMinutes)
            : base(ticketId, agentId, content)
        {
            DurationMinutes = durationMinutes;
        }

        /// <summary>Kênh: điện thoại.</summary>
        public override InteractionChannel Channel => InteractionChannel.Phone;

        /// <summary>Tóm tắt kèm số phút.</summary>
        // OOP: Đa hình – gọi base.Summary() rồi nối phần riêng
        public override string Summary()
        {
            return base.Summary() + $" ({DurationMinutes} phút)";
        }
    }
}
