using Crm.Core;
using Crm.Core.Enums;
using Crm.Core.Models;

namespace Crm.ConsoleApp.Menus
{
    /// <summary>
    /// Menu khách hàng: danh sách, tìm, thêm, sửa, xóa, lịch sử tương tác.
    /// </summary>
    public class CustomerMenu : MenuBase
    {
        /// <summary>Nhận facade qua constructor.</summary>
        public CustomerMenu(CrmFacade crm) : base(crm)
        {
        }

        /// <inheritdoc />
        protected override string Title => "KHÁCH HÀNG";

        /// <inheritdoc />
        protected override string[] Options => new[]
        {
            "1. Danh sách", "2. Tìm kiếm", "3. Thêm", "4. Sửa", "5. Xóa", "6. Lịch sử tương tác của khách"
        };

        /// <inheritdoc />
        protected override bool Handle(int choice)
        {
            switch (choice)
            {
                case 1: PrintTable(Crm.GetCustomers()); return true;
                case 2: PrintTable(Crm.SearchCustomers(InputHelper.ReadString("Từ khóa (tên, email, công ty): "))); return true;
                case 3: Add(); return true;
                case 4: Edit(); return true;
                case 5: Delete(); return true;
                case 6: PrintHistory(); return true;
                default: return false;
            }
        }

        private void Add()
        {
            string name = InputHelper.ReadString("Họ tên: ");
            string email = InputHelper.ReadString("Email: ");
            string phone = InputHelper.ReadString("Số điện thoại (Enter để bỏ trống): ", true);
            CustomerTier tier = InputHelper.ReadEnum<CustomerTier>("Hạng");
            string company = InputHelper.ReadString("Công ty (Enter để bỏ trống): ", true);
            Customer customer = Crm.AddCustomer(name, email, phone, tier, company);
            InputHelper.Success($"Đã thêm {customer}");
        }

        private void Edit()
        {
            Customer old = Crm.GetCustomer(InputHelper.ReadInt("Id khách cần sửa: "));
            Console.WriteLine($"Đang sửa {old}. Enter để giữ giá trị cũ.");
            string name = KeepOld(InputHelper.ReadString($"Họ tên [{old.FullName}]: ", true), old.FullName);
            string email = KeepOld(InputHelper.ReadString($"Email [{old.Email}]: ", true), old.Email);
            string phone = KeepOld(InputHelper.ReadString($"Số điện thoại [{old.Phone}]: ", true), old.Phone);
            CustomerTier tier = InputHelper.ReadOptionalEnum<CustomerTier>($"Hạng [{old.Tier}]") ?? old.Tier;
            string company = KeepOld(InputHelper.ReadString($"Công ty [{old.Company}]: ", true), old.Company);
            Crm.UpdateCustomer(old.Id, name, email, phone, tier, company);
            InputHelper.Success($"Đã cập nhật {Crm.GetCustomer(old.Id)}");
        }

        private void Delete()
        {
            Customer customer = Crm.GetCustomer(InputHelper.ReadInt("Id khách cần xóa: "));
            if (!InputHelper.Confirm($"Xóa {customer.FullName}?"))
            {
                return;
            }
            Crm.DeleteCustomer(customer.Id);
            InputHelper.Success($"Đã xóa {customer.FullName}");
        }

        private void PrintHistory()
        {
            Customer customer = Crm.GetCustomer(InputHelper.ReadInt("Id khách: "));
            var history = Crm.GetCustomerHistory(customer.Id).ToList();
            Console.WriteLine($"Lịch sử tương tác của {customer.FullName}: {history.Count} lần");
            foreach (Interaction interaction in history)
            {
                // OOP: Đa hình – mỗi lớp con tự in Summary() theo cách riêng
                Console.WriteLine($"  Ticket #{interaction.TicketId} {interaction.Summary()}");
            }
        }

        private static void PrintTable(IEnumerable<Customer> customers)
        {
            var list = customers.ToList();
            Console.WriteLine($"{"Id",-4}{"Họ tên",-22}{"Email",-26}{"Điện thoại",-12}{"Hạng",-9}Công ty");
            foreach (Customer c in list)
            {
                Console.WriteLine($"{c.Id,-4}{InputHelper.Fit(c.FullName, 21)} {InputHelper.Fit(c.Email, 25)} " +
                                  $"{c.Phone,-12}{c.Tier,-9}{c.Company}");
            }
            Console.WriteLine($"Tổng: {list.Count} khách");
        }

        private static string KeepOld(string input, string old)
        {
            return input.Length == 0 ? old : input;
        }
    }
}
