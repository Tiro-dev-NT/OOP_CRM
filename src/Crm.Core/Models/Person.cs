using System.Text.Json.Serialization;
using Crm.Core.Exceptions;

namespace Crm.Core.Models
{
    /// <summary>
    /// Lớp cha trừu tượng cho mọi người trong hệ thống (khách hàng, nhân viên).
    /// </summary>
    // OOP: Trừu tượng + Đóng gói – không tạo được Person trực tiếp; dữ liệu chỉ vào qua setter có kiểm tra
    public abstract class Person : IEntity
    {
        private const int PhoneLength = 10;

        private string _fullName = "";
        private string _email = "";
        private string _phone = "";

        /// <summary>Mã định danh.</summary>
        public int Id { get; set; }

        /// <summary>Họ tên, không được rỗng (luật R2).</summary>
        public string FullName
        {
            get => _fullName;
            set
            {
                // OOP: Đóng gói – setter tự kiểm tra, đối tượng không bao giờ giữ dữ liệu sai
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ValidationException("Họ tên không được để trống");
                }
                _fullName = value.Trim();
            }
        }

        /// <summary>Email, phải có '@' và '.' (luật R2).</summary>
        public string Email
        {
            get => _email;
            set
            {
                string email = (value ?? "").Trim();
                if (!email.Contains('@') || !email.Contains('.'))
                {
                    throw new ValidationException("Email không hợp lệ: phải có '@' và '.'");
                }
                _email = email;
            }
        }

        /// <summary>Số điện thoại: để trống, hoặc đúng 10 chữ số bắt đầu bằng 0 (luật R2).</summary>
        public string Phone
        {
            get => _phone;
            set
            {
                string phone = (value ?? "").Trim();
                if (phone.Length > 0 && !IsValidPhone(phone))
                {
                    throw new ValidationException("Số điện thoại phải gồm đúng 10 chữ số và bắt đầu bằng 0");
                }
                _phone = phone;
            }
        }

        /// <summary>Dùng cho JSON.</summary>
        protected Person()
        {
        }

        /// <summary>Tạo người mới; gán qua property để được kiểm tra.</summary>
        protected Person(string fullName, string email, string phone)
        {
            FullName = fullName;
            Email = email;
            Phone = phone;
        }

        /// <summary>Vai trò hiển thị; mỗi lớp con tự trả lời.</summary>
        // OOP: Trừu tượng – lớp con bắt buộc cài đặt
        [JsonIgnore]
        public abstract string Role { get; }

        /// <summary>Ví dụ: "#3 Nguyễn Văn An (Khách hàng) - an@gmail.com".</summary>
        public override string ToString()
        {
            return $"#{Id} {FullName} ({Role}) - {Email}";
        }

        private static bool IsValidPhone(string phone)
        {
            return phone.Length == PhoneLength && phone[0] == '0' && phone.All(char.IsDigit);
        }
    }
}
