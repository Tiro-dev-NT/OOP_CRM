# Coding convention – CRM Nhóm 22

Áp dụng cho toàn bộ `src/`.

## Kỹ thuật

- C# .NET 8, `Nullable` và `ImplicitUsings` bật. Không dùng gói NuGet ngoài thư viện chuẩn.
- Mức sinh viên năm 2: không record, primary constructor, reflection, async, DI container.
  Được dùng: class, abstract class, interface, enum, property, generic có `where`, LINQ cơ bản, switch expression, `EventHandler<T>`, lambda.
- Mỗi kiểu một file, tên file trùng tên kiểu, namespace trùng thư mục (`Crm.Core.Models`, `Crm.Core.Services`…).
- `Crm.Core` không gọi `Console` hay WinForms: chỉ ném ngoại lệ, giao diện bắt và hiển thị.

## Đặt tên và trình bày

| Thứ | Quy tắc | Ví dụ |
| --- | --- | --- |
| Lớp, phương thức, property, enum | PascalCase | `SupportTicket`, `StartProgress()` |
| Interface | Tiền tố I | `IRepository<T>`, `INotifier` |
| Biến cục bộ, tham số | camelCase | `ticketId`, `resolutionNote` |
| Field private | `_camelCase`, ưu tiên `readonly` | `_items`, `_tickets` |
| Hằng số | PascalCase, không để số trần | `const int DefaultMaxOpenTickets = 5;` |
| Control WinForms | tiền tố loại control | `btnCreate`, `txtSearch`, `cboState`, `dgvTickets`, `lstHistory` |
| Ngoặc nhọn | Xuống dòng (Allman), thụt 4 dấu cách | |
| Tên trong code | Tiếng Anh | |
| Comment, chữ hiển thị, thông báo lỗi | Tiếng Việt có dấu | `throw new ValidationException("Email không hợp lệ");` |
| Public API | `/// <summary>` ngắn bằng tiếng Việt | |
| Phương thức | khoảng 30 dòng trở xuống; dài hơn thì tách | |

## Comment để học

Chỗ thể hiện một khái niệm OOP có một dòng `// OOP: <nhãn> – <giải thích>`.
Nhãn dùng: Đóng gói, Trừu tượng, Kế thừa, Đa hình, Interface, Generic, Ngoại lệ, Sự kiện, Factory, Singleton, Observer, Facade, Iterator.
Tìm nhanh: `git grep -n "// OOP:"`.

## Git

- Mỗi bước B0–B15 một commit, message dạng `feat(B3): Person, Customer, Agent, Supervisor`.
- Mỗi người tự commit phần mình sở hữu để lịch sử đúng tên.
