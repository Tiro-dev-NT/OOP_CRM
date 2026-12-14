using Crm.Core.Enums;
using Crm.Core.Factories;
using Crm.Core.Models;

namespace Crm.Core.Data
{
    /// <summary>
    /// Dữ liệu mẫu cho lần chạy đầu và buổi demo.
    /// </summary>
    public static class SeedData
    {
        /// <summary>
        /// 5 khách (2 VIP), 3 nhân viên (1 trưởng nhóm), 6 ticket đủ 4 trạng thái, 7 tương tác đủ 3 kênh.
        /// Ticket đi qua chính AssignTo/StartProgress/Resolve/Close nên dữ liệu mẫu tuân luật.
        /// Tương tác chỉ thêm vào repository; CrmFacade dựng lại History của ticket khi khởi động.
        /// </summary>
        public static CrmDataContext Create()
        {
            var data = new CrmDataContext();
            DateTime now = DateTime.Now;
            AddCustomers(data, now);
            AddAgents(data);
            AddTickets(data, now);
            AddInteractions(data, now);
            return data;
        }

        private static void AddCustomers(CrmDataContext data, DateTime now)
        {
            data.Customers.Add(new Customer("Nguyễn Văn An", "an.nguyen@gmail.com", "0912345678", CustomerTier.Vip, "Công ty Minh Phát") { CreatedAt = now.AddDays(-30) });
            data.Customers.Add(new Customer("Trần Thị Bình", "binh.tran@yahoo.com", "0987654321", CustomerTier.Regular) { CreatedAt = now.AddDays(-25) });
            data.Customers.Add(new Customer("Lê Hoàng Cường", "cuong.le@outlook.com", "", CustomerTier.Regular, "Cửa hàng Cường Lê") { CreatedAt = now.AddDays(-20) });
            data.Customers.Add(new Customer("Phạm Thu Dung", "dung.pham@gmail.com", "0901122334", CustomerTier.Vip, "Tập đoàn Sao Mai") { CreatedAt = now.AddDays(-15) });
            data.Customers.Add(new Customer("Hoàng Minh Đức", "duc.hoang@gmail.com", "0933445566", CustomerTier.Regular) { CreatedAt = now.AddDays(-10) });
        }

        private static void AddAgents(CrmDataContext data)
        {
            data.Agents.Add(new Supervisor("Đỗ Thị Mai", "mai.do@crm.vn", "0911000001", "CSKH"));
            data.Agents.Add(new Agent("Vũ Văn Hùng", "hung.vu@crm.vn", "0911000002", "CSKH"));
            data.Agents.Add(new Agent("Bùi Thu Hà", "ha.bui@crm.vn", "0911000003", "Kỹ thuật"));
        }

        private static void AddTickets(CrmDataContext data, DateTime now)
        {
            // #1 InProgress
            SupportTicket t1 = AddTicket(data, "Không đăng nhập được", "Báo sai mật khẩu dù đã đổi", 1, TicketPriority.High, now.AddDays(-3));
            t1.AssignTo(2);
            t1.StartProgress();

            // #2 Open, chưa phân công
            AddTicket(data, "Sai số tiền hóa đơn tháng 11", "Bị tính trùng phí dịch vụ", 2, TicketPriority.Medium, now.AddDays(-2));

            // #3 Resolved
            SupportTicket t3 = AddTicket(data, "Ứng dụng chạy chậm", "Mở danh sách đơn hàng mất hơn 10 giây", 3, TicketPriority.Low, now.AddDays(-4));
            t3.AssignTo(3);
            t3.StartProgress();
            t3.Resolve("Đã xóa bộ nhớ đệm và nâng cấp gói máy chủ");

            AddClosedAndPendingTickets(data, now);
        }

        private static void AddClosedAndPendingTickets(CrmDataContext data, DateTime now)
        {
            // #4 Closed
            SupportTicket t4 = AddTicket(data, "Mất dữ liệu đơn hàng", "Đơn hàng ngày 01/12 biến mất", 4, TicketPriority.Urgent, now.AddDays(-6));
            t4.AssignTo(1);
            t4.StartProgress();
            t4.Resolve("Khôi phục từ bản sao lưu đêm 01/12");
            t4.Close();

            // #5 Open, đã phân công nhưng chưa bắt đầu
            SupportTicket t5 = AddTicket(data, "Đổi sang gói dịch vụ năm", "", 5, TicketPriority.Medium, now.AddDays(-1));
            t5.AssignTo(2);

            // #6 Closed
            SupportTicket t6 = AddTicket(data, "Yêu cầu xuất hóa đơn VAT", "Cần hóa đơn cho quý 4", 1, TicketPriority.High, now.AddDays(-8));
            t6.AssignTo(3);
            t6.StartProgress();
            t6.Resolve("Đã gửi hóa đơn điện tử qua email");
            t6.Close();
        }

        private static SupportTicket AddTicket(CrmDataContext data, string title, string description,
                                               int customerId, TicketPriority priority, DateTime createdAt)
        {
            var ticket = new SupportTicket(title, description, customerId, priority) { CreatedAt = createdAt };
            return data.Tickets.Add(ticket);
        }

        private static void AddInteractions(CrmDataContext data, DateTime now)
        {
            AddInteraction(data, InteractionChannel.Phone, 1, 2, "Khách báo lỗi đăng nhập", "7", now.AddDays(-3).AddHours(1));
            AddInteraction(data, InteractionChannel.Email, 1, 2, "Gửi hướng dẫn đặt lại mật khẩu", "Hướng dẫn đặt lại mật khẩu", now.AddDays(-2));
            AddInteraction(data, InteractionChannel.Chat, 3, 3, "Hỏi thời điểm chậm và thiết bị đang dùng", "12", now.AddDays(-4).AddHours(2));
            AddInteraction(data, InteractionChannel.Email, 3, 3, "Thông báo đã nâng cấp máy chủ", "Kết quả xử lý ứng dụng chậm", now.AddDays(-3));
            AddInteraction(data, InteractionChannel.Phone, 4, 1, "Xác nhận phạm vi dữ liệu bị mất", "15", now.AddDays(-6).AddHours(1));
            AddInteraction(data, InteractionChannel.Email, 4, 1, "Báo đã khôi phục xong", "Khôi phục dữ liệu đơn hàng", now.AddDays(-5));
            AddInteraction(data, InteractionChannel.Chat, 6, 3, "Xin thông tin mã số thuế", "5", now.AddDays(-8).AddHours(3));
        }

        private static void AddInteraction(CrmDataContext data, InteractionChannel channel, int ticketId, int agentId,
                                           string content, string extra, DateTime timestamp)
        {
            Interaction interaction = InteractionFactory.Create(channel, ticketId, agentId, content, extra);
            interaction.Timestamp = timestamp;
            data.Interactions.Add(interaction);
        }
    }
}
