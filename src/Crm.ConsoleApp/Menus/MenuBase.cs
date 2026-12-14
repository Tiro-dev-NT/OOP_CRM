using Crm.Core;
using Crm.Core.Exceptions;

namespace Crm.ConsoleApp.Menus
{
    /// <summary>
    /// Khung chung của mọi menu: in tiêu đề, đọc lựa chọn, bắt lỗi nghiệp vụ, lặp đến khi chọn 0.
    /// </summary>
    // OOP: Trừu tượng + Kế thừa – lớp con chỉ khai báo tiêu đề, lựa chọn và cách xử lý
    public abstract class MenuBase
    {
        /// <summary>Facade dùng chung.</summary>
        protected CrmFacade Crm { get; }

        /// <summary>Nhận facade qua constructor.</summary>
        protected MenuBase(CrmFacade crm)
        {
            Crm = crm;
        }

        /// <summary>Tiêu đề menu.</summary>
        protected abstract string Title { get; }

        /// <summary>Các dòng lựa chọn, ví dụ "1. Danh sách".</summary>
        protected abstract string[] Options { get; }

        /// <summary>Xử lý một lựa chọn; trả false nếu số không có trong menu.</summary>
        protected abstract bool Handle(int choice);

        /// <summary>Lặp đến khi người dùng chọn 0.</summary>
        public void Run()
        {
            while (true)
            {
                PrintHeader();
                int choice = InputHelper.ReadInt("Chọn: ");
                if (choice == 0)
                {
                    return;
                }
                try
                {
                    if (!Handle(choice))
                    {
                        InputHelper.Error("Lựa chọn không hợp lệ.");
                    }
                }
                catch (CrmException ex)
                {
                    // OOP: Ngoại lệ – lõi ném, giao diện bắt và hiển thị
                    InputHelper.Error(ex.Message);
                }
            }
        }

        private void PrintHeader()
        {
            Console.WriteLine();
            InputHelper.WriteColor($"===== {Title} =====", ConsoleColor.Cyan);
            foreach (string option in Options)
            {
                Console.WriteLine(option);
            }
            Console.WriteLine("0. Quay lại");
        }

        /// <summary>Tên khách theo Id; khách đã xóa thì ghi rõ.</summary>
        protected string CustomerName(int customerId)
        {
            var customer = Crm.GetCustomers().FirstOrDefault(c => c.Id == customerId);
            return customer?.FullName ?? $"#{customerId} (đã xóa)";
        }

        /// <summary>Tên nhân viên theo Id; null thì "(chưa giao)".</summary>
        protected string AgentName(int? agentId)
        {
            if (agentId == null)
            {
                return "(chưa giao)";
            }
            var agent = Crm.GetAgents().FirstOrDefault(a => a.Id == agentId);
            return agent?.FullName ?? $"#{agentId}";
        }
    }
}
