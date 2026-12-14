using Crm.Core.Exceptions;

namespace Crm.WinFormsApp.Views
{
    /// <summary>
    /// Các hàm giao diện dùng chung: tạo lưới, nút, hiển thị lỗi, chạy thao tác an toàn.
    /// </summary>
    public static class UiHelper
    {
        /// <summary>Tiêu đề hộp thoại khi thao tác bị từ chối.</summary>
        public const string ErrorTitle = "Không thể thực hiện";

        /// <summary>
        /// Chạy một thao tác; lỗi nghiệp vụ thì hiện MessageBox thay vì làm sập app. Trả true nếu thành công.
        /// </summary>
        // OOP: Ngoại lệ – lõi ném CrmException, giao diện bắt ở một chỗ
        public static bool Try(Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (CrmException ex)
            {
                MessageBox.Show(ex.Message, ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        /// <summary>Lưới chỉ đọc, chọn cả dòng.</summary>
        public static DataGridView CreateGrid(string name)
        {
            return new DataGridView
            {
                Name = name,
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = SystemColors.Window
            };
        }

        /// <summary>Gắn dữ liệu cho lưới rồi đặt tên cột tiếng Việt theo thứ tự.</summary>
        public static void Bind<T>(DataGridView grid, List<T> rows, params string[] headers)
        {
            grid.DataSource = null;
            grid.DataSource = rows;
            for (int i = 0; i < headers.Length && i < grid.Columns.Count; i++)
            {
                grid.Columns[i].HeaderText = headers[i];
            }
            if (grid.Columns.Count > 0 && headers.Length > 0 && headers[0] == "Id")
            {
                grid.Columns[0].FillWeight = 25;   // cột Id hẹp lại
            }
        }

        /// <summary>Id ở cột đầu của dòng đang chọn; chưa chọn thì báo và trả null.</summary>
        public static int? SelectedId(DataGridView grid)
        {
            if (grid.CurrentRow?.Cells[0].Value is int id)
            {
                return id;
            }
            MessageBox.Show("Hãy chọn một dòng trước.", ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }

        /// <summary>Tạo nút có tên và chữ.</summary>
        public static Button CreateButton(string name, string text, EventHandler onClick)
        {
            var button = new Button { Name = name, Text = text, AutoSize = true, Padding = new Padding(6, 2, 6, 2) };
            button.Click += onClick;
            return button;
        }

        /// <summary>Thanh nút nằm ngang ở trên cùng.</summary>
        public static FlowLayoutPanel CreateToolbar(params Control[] controls)
        {
            var panel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(4) };
            panel.Controls.AddRange(controls);
            return panel;
        }

        /// <summary>Hộp thoại đơn giản chỉ hiện danh sách dòng chữ.</summary>
        public static void ShowLines(string title, IEnumerable<string> lines)
        {
            using var form = new Form { Text = title, Width = 720, Height = 400, StartPosition = FormStartPosition.CenterParent };
            var list = new ListBox { Dock = DockStyle.Fill, HorizontalScrollbar = true };
            list.Items.AddRange(lines.Cast<object>().ToArray());
            if (list.Items.Count == 0)
            {
                list.Items.Add("(Chưa có dữ liệu)");
            }
            form.Controls.Add(list);
            form.ShowDialog();
        }
    }
}
