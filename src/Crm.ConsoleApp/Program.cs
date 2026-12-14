using System.Text;
using Crm.ConsoleApp;
using Crm.ConsoleApp.Menus;
using Crm.Core;
using Crm.Core.Exceptions;
using Crm.Core.Logging;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

CrmFacade? crm = StartCrm();
if (crm == null)
{
    return;
}

// OOP: Observer + Interface – giao diện đăng ký sự kiện của facade, hiển thị qua INotifier
INotifier notifier = new ConsoleNotifier();
crm.TicketStateChanged += (sender, e) =>
    notifier.Notify($"Ticket #{e.TicketId} chuyển {e.OldState} → {e.NewState}");

new MainMenu(crm).Run();
Console.WriteLine("Tạm biệt!");

// Nạp dữ liệu; file JSON hỏng thì báo lỗi rõ và cho chọn tạo lại dữ liệu mẫu.
static CrmFacade? StartCrm()
{
    try
    {
        return CrmBootstrap.Create();
    }
    catch (CrmException ex)
    {
        InputHelper.Error(ex.Message);
        string path = CrmBootstrap.DefaultDataPath;
        if (!InputHelper.Confirm($"Đổi tên file hỏng thành \"{path}.hong\" và tạo lại dữ liệu mẫu?"))
        {
            Console.WriteLine("Hãy sửa hoặc xóa file dữ liệu rồi chạy lại.");
            return null;
        }
        File.Move(path, path + ".hong", overwrite: true);
        return CrmBootstrap.Create();
    }
}
