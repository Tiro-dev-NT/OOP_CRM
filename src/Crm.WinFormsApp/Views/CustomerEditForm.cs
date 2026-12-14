using Crm.Core.Enums;
using Crm.Core.Models;

namespace Crm.WinFormsApp.Views
{
    /// <summary>
    /// Form nhỏ để thêm hoặc sửa khách hàng.
    /// </summary>
    public static class CustomerEditForm
    {
        /// <summary>
        /// Hiện form; customer null nghĩa là thêm mới. save là thao tác lưu (thêm hoặc sửa) gọi xuống facade.
        /// </summary>
        public static bool Show(IWin32Window owner, Customer? customer,
                                Action<string, string, string, CustomerTier, string> save)
        {
            var builder = new FormBuilder(customer == null ? "Thêm khách hàng" : $"Sửa khách #{customer.Id}");
            var txtName = builder.Add("Họ tên", new TextBox { Name = "txtName", Text = customer?.FullName ?? "" });
            var txtEmail = builder.Add("Email", new TextBox { Name = "txtEmail", Text = customer?.Email ?? "" });
            var txtPhone = builder.Add("Điện thoại", new TextBox { Name = "txtPhone", Text = customer?.Phone ?? "" });
            var cboTier = builder.Add("Hạng", FormBuilder.Combo("cboTier",
                Enum.GetValues<CustomerTier>().Cast<object>().ToArray(), customer?.Tier));
            var txtCompany = builder.Add("Công ty", new TextBox { Name = "txtCompany", Text = customer?.Company ?? "" });

            return builder.ShowDialog(owner, () => UiHelper.Try(() =>
                save(txtName.Text, txtEmail.Text, txtPhone.Text, (CustomerTier)cboTier.SelectedItem!, txtCompany.Text)));
        }
    }
}
