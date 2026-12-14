using Crm.Core;

namespace Crm.ConsoleApp.Menus
{
    /// <summary>
    /// Menu báo cáo: in lần lượt 5 báo cáo.
    /// </summary>
    public class ReportMenu : MenuBase
    {
        private const int TopCustomerCount = 3;

        /// <summary>Nhận facade qua constructor.</summary>
        public ReportMenu(CrmFacade crm) : base(crm)
        {
        }

        /// <inheritdoc />
        protected override string Title => "BÁO CÁO";

        /// <inheritdoc />
        protected override string[] Options => new[] { "1. Xem toàn bộ báo cáo" };

        /// <inheritdoc />
        protected override bool Handle(int choice)
        {
            if (choice != 1)
            {
                return false;
            }
            PrintByState();
            PrintWorkload();
            Console.WriteLine($"\n[3] Thời gian xử lý trung bình: {Crm.ReportAverageResolveHours():0.0} giờ");
            PrintTopCustomers();
            PrintByChannel();
            return true;
        }

        private void PrintByState()
        {
            Console.WriteLine("\n[1] Số ticket theo trạng thái");
            foreach (var pair in Crm.ReportByState())
            {
                Console.WriteLine($"  {pair.Key,-12}{pair.Value}");
            }
        }

        private void PrintWorkload()
        {
            Console.WriteLine("\n[2] Khối lượng theo nhân viên");
            Console.WriteLine($"  {"Nhân viên",-20}{"Đang mở",-9}Đã giải quyết");
            foreach (var row in Crm.ReportWorkload())
            {
                Console.WriteLine($"  {InputHelper.Fit(row.AgentName, 19)} {row.OpenCount,-9}{row.ResolvedCount}");
            }
        }

        private void PrintTopCustomers()
        {
            Console.WriteLine($"\n[4] Top {TopCustomerCount} khách nhiều ticket nhất");
            foreach (var row in Crm.ReportTopCustomers(TopCustomerCount))
            {
                Console.WriteLine($"  {InputHelper.Fit(row.CustomerName, 24)} {row.TicketCount} ticket");
            }
        }

        private void PrintByChannel()
        {
            Console.WriteLine("\n[5] Số tương tác theo kênh");
            foreach (var pair in Crm.ReportByChannel())
            {
                Console.WriteLine($"  {pair.Key,-8}{pair.Value}");
            }
        }
    }
}
