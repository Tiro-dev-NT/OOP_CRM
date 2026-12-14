using Crm.Core.Models;

namespace Crm.Core.Data
{
    /// <summary>
    /// Kho chứa chung cho mọi loại đối tượng có Id.
    /// </summary>
    // OOP: Interface + Generic có ràng buộc – T phải là lớp và có Id (IEntity)
    public interface IRepository<T> where T : class, IEntity
    {
        /// <summary>Id == 0 thì cấp Id mới; Id &gt; 0 (khi nạp JSON) thì giữ Id và nâng bộ đếm.</summary>
        T Add(T item);

        /// <summary>Không có thì ném NotFoundException.</summary>
        T GetById(int id);

        /// <summary>Mọi phần tử, sắp theo Id.</summary>
        IReadOnlyList<T> GetAll();

        /// <summary>Lọc theo điều kiện truyền vào.</summary>
        IEnumerable<T> Find(Func<T, bool> predicate);

        /// <summary>Ghi đè phần tử có cùng Id; Id phải tồn tại.</summary>
        void Update(T item);

        /// <summary>Xóa theo Id; trả về false nếu không có.</summary>
        bool Remove(int id);

        /// <summary>Số phần tử.</summary>
        int Count { get; }
    }
}
