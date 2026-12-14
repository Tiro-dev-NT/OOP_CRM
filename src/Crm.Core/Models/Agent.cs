using System.Text.Json.Serialization;
using Crm.Core.Exceptions;

namespace Crm.Core.Models
{
    /// <summary>
    /// Nhân viên chăm sóc khách hàng, người được giao xử lý ticket.
    /// </summary>
    // OOP: Kế thừa – Agent là một Person. Thuộc tính JsonDerivedType giúp JSON nhớ đúng lớp con (Supervisor).
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(Agent), "agent")]
    [JsonDerivedType(typeof(Supervisor), "supervisor")]
    public class Agent : Person
    {
        /// <summary>Số ticket đang mở tối đa mặc định của một nhân viên.</summary>
        public const int DefaultMaxOpenTickets = 5;

        private int _maxOpenTickets = DefaultMaxOpenTickets;

        /// <summary>Phòng ban.</summary>
        public string Department { get; set; } = "CSKH";

        /// <summary>Số ticket Open/InProgress tối đa được giữ cùng lúc; phải lớn hơn 0.</summary>
        public int MaxOpenTickets
        {
            get => _maxOpenTickets;
            set
            {
                if (value <= 0)
                {
                    throw new ValidationException("Số ticket tối đa phải lớn hơn 0");
                }
                _maxOpenTickets = value;
            }
        }

        /// <summary>Nhân viên còn hoạt động hay không; chỉ đổi qua Activate/Deactivate.</summary>
        // OOP: Đóng gói – private set, bên ngoài chỉ đọc
        [JsonInclude]
        public bool IsActive { get; private set; } = true;

        /// <summary>Dùng cho JSON.</summary>
        public Agent()
        {
        }

        /// <summary>Tạo nhân viên mới.</summary>
        public Agent(string fullName, string email, string phone, string department)
            : base(fullName, email, phone)
        {
            Department = string.IsNullOrWhiteSpace(department) ? "CSKH" : department.Trim();
        }

        /// <summary>Cho nhân viên hoạt động trở lại.</summary>
        public void Activate()
        {
            IsActive = true;
        }

        /// <summary>Ngừng hoạt động nhân viên (kiểm tra luật R13 nằm ở AgentService).</summary>
        public void Deactivate()
        {
            IsActive = false;
        }

        /// <summary>Vai trò hiển thị.</summary>
        public override string Role => "Nhân viên CSKH";

        /// <summary>Có quyền phân công lại ticket không. Nhân viên thường: không.</summary>
        // OOP: Đa hình – virtual, Supervisor override thành true
        [JsonIgnore]
        public virtual bool CanReassign => false;
    }
}
