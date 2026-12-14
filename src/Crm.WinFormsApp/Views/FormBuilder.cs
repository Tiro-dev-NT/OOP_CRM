namespace Crm.WinFormsApp.Views
{
    /// <summary>
    /// Dựng nhanh một form nhập liệu dạng "nhãn – ô nhập" theo từng dòng, có nút Lưu/Hủy.
    /// </summary>
    public class FormBuilder
    {
        private readonly Form _form;
        private readonly TableLayoutPanel _table;

        /// <summary>Tạo form trống với tiêu đề.</summary>
        public FormBuilder(string title)
        {
            _form = new Form
            {
                Text = title,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(10)
            };
            _table = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Dock = DockStyle.Fill };
            _form.Controls.Add(_table);
        }

        /// <summary>Thêm một dòng nhãn + điều khiển, trả lại chính điều khiển đó.</summary>
        public T Add<T>(string label, T control) where T : Control
        {
            _table.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 8, 3, 3) });
            control.Width = 280;
            _table.Controls.Add(control);
            return control;
        }

        /// <summary>
        /// Hiện form. onSave trả true thì đóng form; false (ví dụ lỗi nghiệp vụ) thì giữ form để sửa.
        /// </summary>
        public bool ShowDialog(IWin32Window owner, Func<bool> onSave)
        {
            var btnSave = new Button { Text = "Lưu", AutoSize = true };
            var btnCancel = new Button { Text = "Hủy", AutoSize = true, DialogResult = DialogResult.Cancel };
            btnSave.Click += (s, e) =>
            {
                if (onSave())
                {
                    _form.DialogResult = DialogResult.OK;
                }
            };
            var buttons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
            buttons.Controls.Add(btnCancel);
            buttons.Controls.Add(btnSave);
            _table.Controls.Add(new Label());
            _table.Controls.Add(buttons);
            _form.AcceptButton = btnSave;
            _form.CancelButton = btnCancel;
            using (_form)
            {
                return _form.ShowDialog(owner) == DialogResult.OK;
            }
        }

        /// <summary>Ô chọn từ danh sách enum hoặc đối tượng.</summary>
        public static ComboBox Combo(string name, object[] items, object? selected = null)
        {
            var combo = new ComboBox { Name = name, DropDownStyle = ComboBoxStyle.DropDownList };
            combo.Items.AddRange(items);
            combo.SelectedItem = selected ?? (items.Length > 0 ? items[0] : null);
            return combo;
        }
    }
}
