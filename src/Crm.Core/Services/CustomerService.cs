using Crm.Core.Data;
using Crm.Core.Enums;
using Crm.Core.Exceptions;
using Crm.Core.Models;

namespace Crm.Core.Services
{
    /// <summary>
    /// Nghiệp vụ khách hàng: thêm, sửa, xóa, tìm kiếm.
    /// </summary>
    public class CustomerService
    {
        private readonly IRepository<Customer> _customers;
        private readonly IRepository<SupportTicket> _tickets;

        /// <summary>Nhận repository qua constructor (không tự tạo).</summary>
        public CustomerService(IRepository<Customer> customers, IRepository<SupportTicket> tickets)
        {
            _customers = customers;
            _tickets = tickets;
        }

        /// <summary>Thêm khách; email không được trùng (luật R1).</summary>
        public Customer Create(string fullName, string email, string phone, CustomerTier tier, string company)
        {
            var customer = new Customer(fullName, email, phone, tier, company);   // setter kiểm tra R2
            EnsureEmailUnique(customer.Email, 0);
            return _customers.Add(customer);
        }

        /// <summary>Sửa thông tin khách. Dữ liệu sai thì không đổi gì.</summary>
        public void Update(int id, string fullName, string email, string phone, CustomerTier tier, string company)
        {
            Customer customer = _customers.GetById(id);
            // Kiểm tra trên một bản nháp trước, để lỗi ở trường sau không làm đổi dở trường trước
            var draft = new Customer(fullName, email, phone, tier, company);
            EnsureEmailUnique(draft.Email, id);

            customer.FullName = draft.FullName;
            customer.Email = draft.Email;
            customer.Phone = draft.Phone;
            customer.Tier = draft.Tier;
            customer.Company = draft.Company;
            _customers.Update(customer);
        }

        /// <summary>Xóa khách; còn ticket chưa Closed thì từ chối (luật R12).</summary>
        public void Delete(int id)
        {
            Customer customer = _customers.GetById(id);
            int openCount = _tickets.Find(t => t.CustomerId == id && t.IsOpen).Count();
            if (openCount > 0)
            {
                throw new ValidationException(
                    $"Không thể xóa {customer.FullName}: còn {openCount} ticket chưa đóng");
            }
            _customers.Remove(id);
        }

        /// <summary>Tìm theo tên, email, công ty; không phân biệt hoa thường. Từ khóa trống thì trả tất cả.</summary>
        public IEnumerable<Customer> Search(string keyword)
        {
            string key = (keyword ?? "").Trim();
            if (key.Length == 0)
            {
                return _customers.GetAll();
            }
            return _customers.Find(c => Contains(c.FullName, key) || Contains(c.Email, key) || Contains(c.Company, key));
        }

        /// <summary>Lấy theo Id.</summary>
        public Customer GetById(int id)
        {
            return _customers.GetById(id);
        }

        /// <summary>Mọi khách hàng.</summary>
        public IReadOnlyList<Customer> GetAll()
        {
            return _customers.GetAll();
        }

        private void EnsureEmailUnique(string email, int exceptId)
        {
            bool taken = _customers.Find(c => c.Id != exceptId
                && string.Equals(c.Email, email, StringComparison.OrdinalIgnoreCase)).Any();
            if (taken)
            {
                throw new ValidationException($"Email {email} đã được khách hàng khác sử dụng");
            }
        }

        private static bool Contains(string text, string keyword)
        {
            return text.Contains(keyword, StringComparison.OrdinalIgnoreCase);
        }
    }
}
