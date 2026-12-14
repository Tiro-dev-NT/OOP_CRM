namespace Crm.Core.Exceptions
{
    /// <summary>
    /// Dữ liệu nhập sai hoặc vi phạm luật nghiệp vụ.
    /// </summary>
    // OOP: Ngoại lệ – lớp ngoại lệ tự định nghĩa, kế thừa CrmException
    public class ValidationException : CrmException
    {
        /// <summary>Tạo ngoại lệ với thông báo tiếng Việt.</summary>
        public ValidationException(string message) : base(message)
        {
        }
    }
}
