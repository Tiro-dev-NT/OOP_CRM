# CRM Nhóm 22 – Quản lý dịch vụ chăm sóc khách hàng

Đồ án môn **MI4090 Lập trình hướng đối tượng**, HUST. Ngôn ngữ **C# .NET 8**.

| Thành viên | Vai trò |
| --- | --- |
| Nguyễn Tuấn Trường | Nhóm trưởng: ticket, trạng thái, sự kiện, log, facade phần ticket, TicketMenu, TicketsView/TicketDetailForm |
| Dương Quang Anh | Người, tương tác, repository, JSON, dịch vụ khách/nhân viên/báo cáo, console, MainForm + 3 view |

## Cách chạy

Cần .NET SDK 8 (máy chỉ có .NET 10 vẫn chạy được nhờ `RollForward`).

```powershell
dotnet build CrmApp.sln
dotnet run --project src/Crm.ConsoleApp
dotnet run --project src/Crm.WinFormsApp
```

- Lần chạy đầu chưa có `data/crm-data.json` nên app tạo dữ liệu mẫu (5 khách, 3 nhân viên, 6 ticket, 7 tương tác) và lưu luôn.
- Trước buổi demo: xóa `data/crm-data.json` để tạo lại dữ liệu mẫu.
- Console và WinForms dùng chung file `data/crm-data.json` ở thư mục gốc repo.

## Cấu trúc

```
src/Crm.Core/          lõi: Enums, Exceptions, Models, Events, Data, Factories, Logging, Services, CrmFacade, CrmBootstrap
src/Crm.ConsoleApp/    giao diện console (P1): Program, InputHelper, ConsoleNotifier, Menus/
src/Crm.WinFormsApp/   giao diện WinForms (P3): MainForm, Views/
docs/                  CODING_CONVENTION, uml/ (4 sơ đồ .puml + .png), anh/ (ảnh chụp)
```

Hai giao diện chỉ gọi `CrmFacade`. Lõi không gọi `Console` hay WinForms: lõi ném ngoại lệ, giao diện bắt và hiển thị.

## Chức năng

- **Khách hàng:** danh sách, tìm kiếm (tên, email, công ty), thêm, sửa, xóa, xem lịch sử tương tác.
- **Nhân viên:** danh sách kèm số ticket đang mở và vai trò, thêm (nhân viên hoặc trưởng nhóm), ngừng hoạt động.
- **Ticket:** lọc theo trạng thái, ưu tiên, khách, nhân viên; tạo; phân công; tự động phân công; bắt đầu; ghi tương tác (gọi, email, chat); giải quyết; đóng; mở lại; phân công lại (trưởng nhóm); chi tiết + lịch sử.
- **Báo cáo (LINQ):** số ticket theo trạng thái, khối lượng theo nhân viên, giờ xử lý trung bình, top 3 khách, số tương tác theo kênh.
- **Nhật ký thay đổi:** mọi lần đổi trạng thái ticket trong phiên (AuditLogger).
- **Lưu JSON:** mọi thao tác thay đổi dữ liệu xong thì lưu ngay; file hỏng thì báo rõ, không sập.

## Luật nghiệp vụ R1–R16

Toàn bộ nằm trong `Crm.Core`, giao diện không chứa luật nào. Vi phạm luật thì lõi ném đúng loại ngoại lệ kèm thông báo tiếng Việt. Đã kiểm bằng 61 phép thử tự động (61/61 đạt, 25/12/2026) và chạy trọn kịch bản demo 8 bước.

| Mã | Luật | Đặt ở đâu | Vi phạm thì ném |
| --- | --- | --- | --- |
| R1 | Email khách hàng không trùng nhau; email nhân viên không trùng nhau (không phân biệt hoa thường) | `CustomerService`, `AgentService` | `ValidationException` |
| R2 | Họ tên không rỗng; email có '@' và '.'; số điện thoại để trống hoặc đúng 10 chữ số bắt đầu bằng 0 | setter của `Person` | `ValidationException` |
| R3 | Ticket mới luôn Open, chưa phân công; khách phải tồn tại | `TicketService.Create` | `NotFoundException` |
| R4 | Khách VIP tạo ticket với ưu tiên thấp hơn High thì tự nâng lên High | `TicketService.Create` | (không ném) |
| R5 | Phân công: nhân viên đang hoạt động và còn dưới `MaxOpenTickets`; ticket đang Open hoặc InProgress. Mở lại ticket thì người phụ trách cũng phải đang hoạt động và chưa đủ việc | `TicketService.Assign`, `TicketService.Reopen`, `SupportTicket.AssignTo` | `ValidationException`, `AgentOverloadedException`, `InvalidStateTransitionException` |
| R6 | Tự động phân công: chọn nhân viên ít việc nhất; không còn ai thì báo lỗi | `TicketService.AutoAssign` | `AgentOverloadedException` |
| R7 | Phân công lại: người thao tác phải là trưởng nhóm (`CanReassign`); người nhận phải thỏa R5 | `TicketService.Reassign` | `ValidationException` |
| R8 | Chỉ 4 chuyển trạng thái hợp lệ: Open→InProgress, InProgress→Resolved, Resolved→Closed, Resolved→InProgress (mở lại) | `SupportTicket.ChangeState` | `InvalidStateTransitionException` |
| R9 | Bắt đầu xử lý cần đã có người phụ trách | `SupportTicket.StartProgress` | `InvalidStateTransitionException` |
| R10 | Giải quyết bắt buộc có ghi chú và ghi `ResolvedAt`; mở lại thì xóa hai thông tin này; Closed là trạng thái cuối | `SupportTicket` | `ValidationException`, `InvalidStateTransitionException` |
| R11 | Ghi tương tác: ticket chưa Closed, nhân viên tồn tại, nội dung không rỗng, tham số phụ hợp lệ | `TicketService.AddInteraction`, `InteractionFactory` | `ValidationException`, `NotFoundException` |
| R12 | Không xóa khách hàng còn ticket chưa Closed | `CustomerService.Delete` | `ValidationException` |
| R13 | Không ngừng hoạt động nhân viên còn ticket Open hoặc InProgress | `AgentService.Deactivate` | `ValidationException` |
| R14 | Mỗi lần đổi trạng thái: phát sự kiện → `AuditLogger` ghi log → giao diện hiện thông báo | `SupportTicket`, `TicketService`, `CrmFacade` | |
| R15 | Mọi thao tác thay đổi dữ liệu xong thì lưu JSON ngay | `CrmFacade` | |
| R16 | Danh sách ticket luôn sắp: ưu tiên cao trước, cùng ưu tiên thì tạo trước đứng trước | `TicketService.Filter` (`SupportTicket.CompareTo`) | |

## Ai làm phần nào

| Phần | Trường | Quang Anh |
| --- | --- | --- |
| Lõi | Enums, Exceptions, IEntity, SupportTicket, TicketStateChangedEventArgs, INotifier, AuditLogger, TicketService, CrmFacade.cs, CrmFacade.Tickets.cs | Person, Customer, Agent, Supervisor, Interaction + 3 lớp con, InteractionHistory, InteractionFactory, Data/, CustomerService, AgentService, ReportService, CrmFacade.People.cs, CrmBootstrap |
| Console | Menus/TicketMenu | Program, InputHelper, ConsoleNotifier, MenuBase, MainMenu, CustomerMenu, AgentMenu, ReportMenu |
| WinForms | TicketsView, TicketDetailForm, StatusBarNotifier | Program, MainForm, CustomersView, CustomerEditForm, AgentsView, ReportView, UiHelper, FormBuilder, IRefreshable |

## Khái niệm OOP → file

Tìm mọi ví dụ: `git grep -n "// OOP:"` (61 chỗ).

| Khái niệm | Ở đâu |
| --- | --- |
| Đóng gói | `SupportTicket.State` `private set` ([SupportTicket.cs:53](src/Crm.Core/Models/SupportTicket.cs)); `InteractionHistory` giấu List; setter kiểm tra trong `Person` ([Person.cs:22](src/Crm.Core/Models/Person.cs)) |
| Trừu tượng | `abstract class Person`, `abstract class Interaction`, `MenuBase` |
| Kế thừa | `Customer, Agent : Person`; `Supervisor : Agent`; 3 lớp con của `Interaction`; 5 menu kế thừa `MenuBase` |
| Đa hình | `Role`, `CanReassign`, `Summary()` override; `TicketService.Reassign` chỉ hỏi `CanReassign`; vòng foreach in lịch sử |
| Interface | `IEntity`, `IRepository<T>`, `INotifier`, `IComparable<SupportTicket>`, `IEnumerable<Interaction>`, `IRefreshable` |
| Generic | `IRepository<T>`, `InMemoryRepository<T>` với `where T : class, IEntity`; `InputHelper.ReadEnum<TEnum>` |
| Ngoại lệ tự định nghĩa | `CrmException` và 4 lớp con; ném ở Core, bắt ở `MenuBase.Run` và `UiHelper.Try` |
| Delegate, event | `event EventHandler<TicketStateChangedEventArgs>` (SupportTicket → TicketService → CrmFacade → giao diện); `Func<T,bool>` trong `Find` |
| Mẫu thiết kế | Factory (`InteractionFactory`), Singleton (`AuditLogger`), Observer (`StateChanged`), Facade (`CrmFacade`), Iterator (`InteractionHistory`), Repository (`InMemoryRepository<T>`) |

## Sơ đồ

| Sơ đồ | File |
| --- | --- |
| Lớp | [docs/uml/class.png](docs/uml/class.png) |
| Trạng thái ticket | [docs/uml/state.png](docs/uml/state.png) |
| Use case | [docs/uml/usecase.png](docs/uml/usecase.png) |
| Tuần tự "Giải quyết ticket" | [docs/uml/sequence-resolve.png](docs/uml/sequence-resolve.png) |

## Ảnh chụp

![Danh sách ticket](docs/anh/winforms-ticket.png)
![Chi tiết ticket](docs/anh/winforms-chi-tiet-ticket.png)
![Báo cáo](docs/anh/winforms-bao-cao.png)

