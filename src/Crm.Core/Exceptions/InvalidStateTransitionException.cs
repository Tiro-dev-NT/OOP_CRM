namespace Crm.Core.Exceptions
{
    /// <summary>
    /// Chuyển trạng thái ticket không hợp lệ.
    /// </summary>
    // OOP: Ngoại lệ – lớp ngoại lệ tự định nghĩa, kế thừa CrmException
    public class InvalidStateTransitionException : CrmException
    {
        /// <summary>Tạo ngoại lệ với thông báo tiếng Việt.</summary>
        public InvalidStateTransitionException(string message) : base(message)
        {
        }
    }
}
