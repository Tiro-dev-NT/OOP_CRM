using Crm.Core.Enums;

namespace Crm.Core.Models
{
    /// <summary>
    /// Khách hàng của dịch vụ chăm sóc khách hàng.
    /// </summary>
    // OOP: Kế thừa – Customer là một Person
    public class Customer : Person
    {
        /// <summary>Hạng khách (thường / VIP).</summary>
        public CustomerTier Tier { get; set; } = CustomerTier.Regular;

        /// <summary>Tên công ty, có thể rỗng.</summary>
        public string Company { get; set; } = "";

        /// <summary>Thời điểm tạo hồ sơ.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>Dùng cho JSON.</summary>
        public Customer()
        {
        }

        /// <summary>Tạo khách hàng mới.</summary>
        public Customer(string fullName, string email, string phone, CustomerTier tier, string company = "")
            : base(fullName, email, phone)
        {
            Tier = tier;
            Company = (company ?? "").Trim();
        }

        /// <summary>Vai trò hiển thị.</summary>
        // OOP: Đa hình – override thuộc tính trừu tượng của Person
        public override string Role => "Khách hàng";
    }
}
