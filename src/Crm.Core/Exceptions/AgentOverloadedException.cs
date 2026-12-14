namespace Crm.Core.Exceptions
{
    /// <summary>
    /// Không còn nhân viên nào nhận thêm được việc.
    /// </summary>
    // OOP: Ngoại lệ – lớp ngoại lệ tự định nghĩa, kế thừa CrmException
    public class AgentOverloadedException : CrmException
    {
        /// <summary>Tạo ngoại lệ với thông báo tiếng Việt.</summary>
        public AgentOverloadedException(string message) : base(message)
        {
        }
    }
}
