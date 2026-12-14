namespace Crm.Core.Exceptions
{
    /// <summary>
    /// Lớp gốc cho mọi lỗi nghiệp vụ của CRM; giao diện chỉ cần bắt lớp này.
    /// </summary>
    // OOP: Ngoại lệ – lớp ngoại lệ tự định nghĩa, kế thừa Exception
    public class CrmException : Exception
    {
        /// <summary>Tạo ngoại lệ với thông báo tiếng Việt.</summary>
        public CrmException(string message) : base(message)
        {
        }
    }
}
