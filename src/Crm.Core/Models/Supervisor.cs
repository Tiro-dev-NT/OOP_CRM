namespace Crm.Core.Models
{
    /// <summary>
    /// Trưởng nhóm: là nhân viên, có thêm quyền phân công lại ticket.
    /// </summary>
    // OOP: Kế thừa nhiều tầng – Supervisor : Agent : Person
    public class Supervisor : Agent
    {
        /// <summary>Dùng cho JSON.</summary>
        public Supervisor()
        {
        }

        /// <summary>Tạo trưởng nhóm mới.</summary>
        public Supervisor(string fullName, string email, string phone, string department)
            : base(fullName, email, phone, department)
        {
        }

        /// <summary>Vai trò hiển thị.</summary>
        // OOP: Đa hình – cùng lời gọi Role nhưng kết quả khác Agent
        public override string Role => "Trưởng nhóm";

        /// <summary>Trưởng nhóm được phân công lại.</summary>
        public override bool CanReassign => true;
    }
}
