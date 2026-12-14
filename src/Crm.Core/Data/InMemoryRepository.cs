using Crm.Core.Exceptions;
using Crm.Core.Models;

namespace Crm.Core.Data
{
    /// <summary>
    /// Cài đặt IRepository bằng Dictionary trong bộ nhớ.
    /// </summary>
    // OOP: Generic – một lớp dùng chung cho Customer, Agent, SupportTicket, Interaction
    public class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
    {
        private readonly Dictionary<int, T> _items = new();
        private int _nextId = 1;

        /// <summary>Số phần tử.</summary>
        public int Count => _items.Count;

        /// <summary>Thêm phần tử, cấp Id nếu chưa có.</summary>
        public T Add(T item)
        {
            ArgumentNullException.ThrowIfNull(item);
            if (item.Id == 0)
            {
                item.Id = _nextId;
            }
            if (_items.ContainsKey(item.Id))
            {
                throw new ValidationException($"{typeof(T).Name} #{item.Id} đã tồn tại");
            }
            _items.Add(item.Id, item);
            // Nâng bộ đếm để Id cấp sau không trùng Id vừa nạp từ JSON
            _nextId = Math.Max(_nextId, item.Id + 1);
            return item;
        }

        /// <summary>Lấy theo Id, không có thì ném NotFoundException.</summary>
        public T GetById(int id)
        {
            if (!_items.TryGetValue(id, out T? item))
            {
                // OOP: Ngoại lệ – báo lỗi bằng ngoại lệ riêng thay vì trả null
                throw new NotFoundException($"Không tìm thấy {typeof(T).Name} #{id}");
            }
            return item;
        }

        /// <summary>Mọi phần tử, sắp theo Id.</summary>
        public IReadOnlyList<T> GetAll()
        {
            return _items.Values.OrderBy(i => i.Id).ToList();
        }

        /// <summary>Lọc bằng một hàm điều kiện (delegate Func).</summary>
        public IEnumerable<T> Find(Func<T, bool> predicate)
        {
            return _items.Values.Where(predicate).OrderBy(i => i.Id).ToList();
        }

        /// <summary>Ghi đè phần tử có cùng Id.</summary>
        public void Update(T item)
        {
            ArgumentNullException.ThrowIfNull(item);
            if (!_items.ContainsKey(item.Id))
            {
                throw new NotFoundException($"Không tìm thấy {typeof(T).Name} #{item.Id}");
            }
            _items[item.Id] = item;
        }

        /// <summary>Xóa theo Id.</summary>
        public bool Remove(int id)
        {
            return _items.Remove(id);
        }
    }
}
