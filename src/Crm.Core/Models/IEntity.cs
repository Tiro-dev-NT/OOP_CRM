namespace Crm.Core.Models
{
    /// <summary>
    /// Mọi đối tượng lưu trong repository đều có Id.
    /// </summary>
    // OOP: Interface – hợp đồng chung để IRepository<T> ràng buộc kiểu
    public interface IEntity
    {
        /// <summary>Mã định danh duy nhất.</summary>
        int Id { get; set; }
    }
}
