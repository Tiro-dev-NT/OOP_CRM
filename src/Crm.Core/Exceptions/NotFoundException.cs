namespace Crm.Core.Exceptions
{
    /// <summary>
    /// Không tìm thấy đối tượng theo Id.
    /// </summary>
    // OOP: Ngoại lệ – lớp ngoại lệ tự định nghĩa, kế thừa CrmException
    public class NotFoundException : CrmException
    {
        /// <summary>Tạo ngoại lệ với thông báo tiếng Việt.</summary>
        public NotFoundException(string message) : base(message)
        {
        }
    }
}
