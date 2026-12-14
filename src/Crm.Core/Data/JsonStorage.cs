using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Crm.Core.Exceptions;

namespace Crm.Core.Data
{
    /// <summary>
    /// Ghi và nạp toàn bộ dữ liệu ra một file JSON.
    /// </summary>
    public class JsonStorage
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            // Giữ nguyên chữ tiếng Việt có dấu trong file cho dễ đọc
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() }
        };

        /// <summary>Lưu dữ liệu; tự tạo thư mục nếu chưa có.</summary>
        public void Save(CrmDataContext data, string path)
        {
            var snapshot = new CrmSnapshot
            {
                Customers = data.Customers.GetAll().ToList(),
                Agents = data.Agents.GetAll().ToList(),
                Tickets = data.Tickets.GetAll().ToList(),
                Interactions = data.Interactions.GetAll().ToList()
            };
            try
            {
                string? folder = Path.GetDirectoryName(Path.GetFullPath(path));
                if (!string.IsNullOrEmpty(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                // Ghi ra file tạm rồi thay thế, để mất điện giữa chừng cũng không hỏng file cũ
                string tempPath = path + ".tmp";
                File.WriteAllText(tempPath, JsonSerializer.Serialize(snapshot, Options));
                File.Move(tempPath, path, overwrite: true);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new CrmException($"Không lưu được dữ liệu vào \"{path}\": {ex.Message}");
            }
        }

        /// <summary>Nạp dữ liệu. File không tồn tại thì trả null; JSON hỏng thì ném CrmException.</summary>
        public CrmDataContext? Load(string path)
        {
            if (!File.Exists(path))
            {
                return null;
            }
            CrmSnapshot? snapshot;
            try
            {
                snapshot = JsonSerializer.Deserialize<CrmSnapshot>(File.ReadAllText(path), Options);
            }
            catch (JsonException ex)
            {
                throw new CrmException($"File dữ liệu \"{path}\" bị hỏng: {ex.Message}");
            }
            catch (NotSupportedException ex)
            {
                throw new CrmException($"File dữ liệu \"{path}\" sai định dạng: {ex.Message}");
            }
            if (snapshot == null)
            {
                throw new CrmException($"File dữ liệu \"{path}\" rỗng");
            }
            return ToContext(snapshot);
        }

        private static CrmDataContext ToContext(CrmSnapshot snapshot)
        {
            var data = new CrmDataContext();
            // Id > 0 nên repository giữ nguyên Id và nâng bộ đếm
            snapshot.Customers.ForEach(c => data.Customers.Add(c));
            snapshot.Agents.ForEach(a => data.Agents.Add(a));
            snapshot.Tickets.ForEach(t => data.Tickets.Add(t));
            snapshot.Interactions.ForEach(i => data.Interactions.Add(i));
            return data;
        }
    }
}
