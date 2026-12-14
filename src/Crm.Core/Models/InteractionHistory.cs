using System.Collections;
using Crm.Core.Enums;

namespace Crm.Core.Models
{
    /// <summary>
    /// Lịch sử tương tác của một ticket. Duyệt được bằng foreach, theo thời gian tăng dần.
    /// </summary>
    // OOP: Iterator + Đóng gói – List nằm private, bên ngoài chỉ thêm và duyệt, không sửa/xóa được
    public class InteractionHistory : IEnumerable<Interaction>
    {
        private readonly List<Interaction> _items = new();

        /// <summary>Thêm một tương tác; null thì ném ArgumentNullException.</summary>
        public void Add(Interaction interaction)
        {
            ArgumentNullException.ThrowIfNull(interaction);
            _items.Add(interaction);
        }

        /// <summary>Số tương tác.</summary>
        public int Count => _items.Count;

        /// <summary>Tương tác mới nhất theo thời gian; chưa có thì null.</summary>
        public Interaction? Latest => _items.OrderByDescending(i => i.Timestamp).FirstOrDefault();

        /// <summary>Lọc theo kênh, theo thời gian tăng dần.</summary>
        public IEnumerable<Interaction> ByChannel(InteractionChannel channel)
        {
            return this.Where(i => i.Channel == channel);
        }

        /// <summary>Duyệt theo thời gian tăng dần.</summary>
        // OOP: Iterator – cài IEnumerable<T> để foreach dùng được
        public IEnumerator<Interaction> GetEnumerator()
        {
            return _items.OrderBy(i => i.Timestamp).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
