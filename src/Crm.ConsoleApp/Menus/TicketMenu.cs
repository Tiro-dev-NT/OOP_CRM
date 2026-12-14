using Crm.Core;
using Crm.Core.Enums;
using Crm.Core.Models;

namespace Crm.ConsoleApp.Menus
{
    /// <summary>
    /// Menu ticket: lọc, tạo, phân công, đổi trạng thái, ghi tương tác, xem chi tiết.
    /// </summary>
    public class TicketMenu : MenuBase
    {
        /// <summary>Nhận facade qua constructor.</summary>
        public TicketMenu(CrmFacade crm) : base(crm)
        {
        }

        /// <inheritdoc />
        protected override string Title => "TICKET";

        /// <inheritdoc />
        protected override string[] Options => new[]
        {
            "1. Danh sách và lọc", "2. Tạo", "3. Phân công", "4. Tự động phân công", "5. Bắt đầu xử lý",
            "6. Ghi tương tác", "7. Giải quyết", "8. Đóng", "9. Mở lại", "10. Phân công lại", "11. Chi tiết + lịch sử"
        };

        /// <inheritdoc />
        protected override bool Handle(int choice)
        {
            switch (choice)
            {
                case 1: ListAndFilter(); return true;
                case 2: Create(); return true;
                case 3: Assign(); return true;
                case 4: AutoAssign(); return true;
                case 5: ChangeState("Bắt đầu xử lý", id => Crm.StartTicket(id)); return true;
                case 6: AddInteraction(); return true;
                case 7: Resolve(); return true;
                case 8: ChangeState("Đóng", id => Crm.CloseTicket(id)); return true;
                case 9: ChangeState("Mở lại", id => Crm.ReopenTicket(id)); return true;
                case 10: Reassign(); return true;
                case 11: PrintDetail(); return true;
                default: return false;
            }
        }

        private void ListAndFilter()
        {
            Console.WriteLine("Bỏ trống để không lọc theo mục đó.");
            TicketState? state = InputHelper.ReadOptionalEnum<TicketState>("Trạng thái");
            TicketPriority? priority = InputHelper.ReadOptionalEnum<TicketPriority>("Ưu tiên");
            int? customerId = InputHelper.ReadOptionalInt("Id khách: ");
            int? agentId = InputHelper.ReadOptionalInt("Id nhân viên: ");
            var tickets = Crm.GetTickets(state, priority, customerId, agentId).ToList();

            Console.WriteLine($"{"Id",-4}{"Ưu tiên",-8}{"Trạng thái",-12}{"Tiêu đề",-30}{"Khách",-18}{"Phụ trách",-18}Tạo lúc");
            foreach (SupportTicket t in tickets)
            {
                Console.WriteLine($"{t.Id,-4}{t.Priority,-8}{t.State,-12}{InputHelper.Fit(t.Title, 29)} " +
                                  $"{InputHelper.Fit(CustomerName(t.CustomerId), 17)} {InputHelper.Fit(AgentName(t.AssignedAgentId), 17)} " +
                                  $"{t.CreatedAt:dd/MM HH:mm}");
            }
            Console.WriteLine($"Tổng: {tickets.Count} ticket (ưu tiên cao trước, cùng ưu tiên thì tạo trước đứng trước)");
        }

        private void Create()
        {
            int customerId = InputHelper.ReadInt("Id khách: ");
            string title = InputHelper.ReadString("Tiêu đề: ");
            string description = InputHelper.ReadString("Mô tả (Enter để bỏ trống): ", true);
            TicketPriority priority = InputHelper.ReadEnum<TicketPriority>("Ưu tiên");
            SupportTicket ticket = Crm.CreateTicket(customerId, title, description, priority);
            InputHelper.Success($"Đã tạo {ticket}");
            if (ticket.Priority != priority)
            {
                InputHelper.WriteColor($"Khách VIP: ưu tiên tự nâng từ {priority} lên {ticket.Priority}", ConsoleColor.Yellow);
            }
        }

        private void Assign()
        {
            int ticketId = InputHelper.ReadInt("Id ticket: ");
            PrintAgentsBrief();
            int agentId = InputHelper.ReadInt("Id nhân viên nhận: ");
            Crm.AssignTicket(ticketId, agentId);
            InputHelper.Success($"Đã giao ticket #{ticketId} cho {AgentName(agentId)}");
        }

        private void AutoAssign()
        {
            int ticketId = InputHelper.ReadInt("Id ticket: ");
            Agent agent = Crm.AutoAssignTicket(ticketId);
            InputHelper.Success($"Đã tự động giao ticket #{ticketId} cho {agent.FullName} " +
                                $"(đang giữ {Crm.CountOpenTickets(agent.Id)} ticket)");
        }

        private void Reassign()
        {
            int ticketId = InputHelper.ReadInt("Id ticket: ");
            int byAgentId = InputHelper.ReadInt("Id người thao tác (phải là trưởng nhóm): ");
            PrintAgentsBrief();
            int newAgentId = InputHelper.ReadInt("Id nhân viên nhận mới: ");
            Crm.ReassignTicket(ticketId, newAgentId, byAgentId);
            InputHelper.Success($"Đã phân công lại ticket #{ticketId} cho {AgentName(newAgentId)}");
        }

        private void AddInteraction()
        {
            int ticketId = InputHelper.ReadInt("Id ticket: ");
            InteractionChannel channel = InputHelper.ReadEnum<InteractionChannel>("Kênh");
            int agentId = InputHelper.ReadInt("Id nhân viên ghi: ");
            string content = InputHelper.ReadString("Nội dung: ");
            string extraPrompt = channel switch
            {
                InteractionChannel.Phone => "Số phút cuộc gọi: ",
                InteractionChannel.Email => "Tiêu đề email: ",
                _ => "Số tin nhắn: "
            };
            string extra = InputHelper.ReadString(extraPrompt, channel == InteractionChannel.Email);
            Interaction interaction = Crm.AddInteraction(ticketId, channel, agentId, content, extra);
            InputHelper.Success($"Đã ghi: {interaction.Summary()}");
        }

        private void Resolve()
        {
            int ticketId = InputHelper.ReadInt("Id ticket: ");
            string note = InputHelper.ReadString("Ghi chú cách giải quyết: ", true);
            Crm.ResolveTicket(ticketId, note);
            InputHelper.Success($"Đã giải quyết ticket #{ticketId}");
        }

        private void ChangeState(string actionName, Action<int> action)
        {
            int ticketId = InputHelper.ReadInt("Id ticket: ");
            action(ticketId);
            InputHelper.Success($"{actionName} ticket #{ticketId}: xong");
        }

        private void PrintDetail()
        {
            SupportTicket t = Crm.GetTicket(InputHelper.ReadInt("Id ticket: "));
            Console.WriteLine(t.ToString());
            Console.WriteLine($"  Khách:      {CustomerName(t.CustomerId)}");
            Console.WriteLine($"  Phụ trách:  {AgentName(t.AssignedAgentId)}");
            Console.WriteLine($"  Mô tả:      {t.Description}");
            Console.WriteLine($"  Tạo lúc:    {t.CreatedAt:dd/MM/yyyy HH:mm}");
            if (t.ResolvedAt != null)
            {
                Console.WriteLine($"  Giải quyết: {t.ResolvedAt:dd/MM/yyyy HH:mm} – {t.ResolutionNote}");
            }
            Console.WriteLine($"  Lịch sử ({t.History.Count} tương tác):");
            // OOP: Iterator + Đa hình – foreach trên InteractionHistory, mỗi phần tử tự in Summary()
            foreach (Interaction interaction in t.History)
            {
                Console.WriteLine($"    {interaction.Summary()}");
            }
        }

        private void PrintAgentsBrief()
        {
            foreach (Agent a in Crm.GetAgents().Where(a => a.IsActive))
            {
                Console.WriteLine($"  #{a.Id} {a.FullName} ({a.Role}) – đang mở {Crm.CountOpenTickets(a.Id)}/{a.MaxOpenTickets}");
            }
        }
    }
}
