using Crm.Core.Data;

namespace Crm.Core
{
    /// <summary>
    /// Khởi động lõi CRM, dùng chung cho console và WinForms.
    /// </summary>
    public static class CrmBootstrap
    {
        /// <summary>Đường dẫn file dữ liệu mặc định (tính từ thư mục đang chạy).</summary>
        public const string DefaultDataPath = "data/crm-data.json";

        /// <summary>
        /// Nạp JSON; chưa có file thì dùng SeedData.Create() và lưu luôn.
        /// File hỏng thì ném CrmException để giao diện báo lỗi.
        /// </summary>
        public static CrmFacade Create(string dataPath = DefaultDataPath)
        {
            var storage = new JsonStorage();
            CrmDataContext? data = storage.Load(dataPath);
            bool isNew = data == null;
            var facade = new CrmFacade(data ?? SeedData.Create(), storage, dataPath);
            if (isNew)
            {
                facade.Save();
            }
            return facade;
        }
    }
}
