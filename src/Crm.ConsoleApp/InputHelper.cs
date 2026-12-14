namespace Crm.ConsoleApp
{
    /// <summary>
    /// Đọc dữ liệu từ bàn phím an toàn: nhập sai thì hỏi lại, không làm app sập.
    /// </summary>
    public static class InputHelper
    {
        /// <summary>Đọc số nguyên, hỏi lại đến khi đúng.</summary>
        public static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(ReadLine().Trim(), out int value))
                {
                    return value;
                }
                Error("Vui lòng nhập một số nguyên.");
            }
        }

        /// <summary>Đọc số nguyên; Enter trống thì trả null.</summary>
        public static int? ReadOptionalInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = ReadLine().Trim();
                if (text.Length == 0)
                {
                    return null;
                }
                if (int.TryParse(text, out int value))
                {
                    return value;
                }
                Error("Vui lòng nhập một số nguyên hoặc để trống.");
            }
        }

        /// <summary>Đọc chuỗi; mặc định không cho để trống.</summary>
        public static string ReadString(string prompt, bool allowEmpty = false)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = ReadLine().Trim();
                if (allowEmpty || text.Length > 0)
                {
                    return text;
                }
                Error("Không được để trống.");
            }
        }

        /// <summary>Đọc một giá trị enum: nhập số hoặc tên (không phân biệt hoa thường).</summary>
        // OOP: Generic – một hàm dùng cho mọi enum nhờ ràng buộc where TEnum : struct, Enum
        public static TEnum ReadEnum<TEnum>(string prompt) where TEnum : struct, Enum
        {
            while (true)
            {
                TEnum? value = ReadOptionalEnum<TEnum>(prompt);
                if (value != null)
                {
                    return value.Value;
                }
                Error("Phải chọn một giá trị.");
            }
        }

        /// <summary>Đọc enum; Enter trống thì trả null.</summary>
        public static TEnum? ReadOptionalEnum<TEnum>(string prompt) where TEnum : struct, Enum
        {
            string options = string.Join(", ", Enum.GetValues<TEnum>().Select(v => $"{Convert.ToInt32(v)}={v}"));
            while (true)
            {
                Console.Write($"{prompt} ({options}): ");
                string text = ReadLine().Trim();
                if (text.Length == 0)
                {
                    return null;
                }
                if (Enum.TryParse(text, true, out TEnum value) && Enum.IsDefined(value))
                {
                    return value;
                }
                Error("Giá trị không hợp lệ, hãy chọn trong danh sách.");
            }
        }

        /// <summary>Hỏi có/không: c = có, k = không.</summary>
        public static bool Confirm(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt} (c/k): ");
                string text = ReadLine().Trim().ToLower();
                if (text == "c")
                {
                    return true;
                }
                if (text == "k")
                {
                    return false;
                }
                Error("Hãy nhập c hoặc k.");
            }
        }

        /// <summary>In lỗi chữ đỏ.</summary>
        public static void Error(string message)
        {
            WriteColor($"✗ {message}", ConsoleColor.Red);
        }

        /// <summary>In thành công chữ xanh.</summary>
        public static void Success(string message)
        {
            WriteColor($"✓ {message}", ConsoleColor.Green);
        }

        /// <summary>Dừng chờ người dùng đọc.</summary>
        public static void Pause()
        {
            Console.Write("Nhấn Enter để tiếp tục...");
            ReadLine();
        }

        /// <summary>In một dòng có màu rồi trả lại màu cũ.</summary>
        public static void WriteColor(string message, ConsoleColor color)
        {
            ConsoleColor old = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ForegroundColor = old;
        }

        /// <summary>Cắt chuỗi dài cho vừa cột bảng.</summary>
        public static string Fit(string text, int width)
        {
            return text.Length <= width ? text.PadRight(width) : text.Substring(0, width - 1) + "…";
        }

        /// <summary>Đọc một dòng; hết dữ liệu vào (đóng bàn phím/chạy bằng file) thì thoát êm.</summary>
        private static string ReadLine()
        {
            string? line = Console.ReadLine();
            if (line == null)
            {
                Console.WriteLine();
                Console.WriteLine("Hết dữ liệu nhập, thoát chương trình.");
                Environment.Exit(0);
            }
            return line;
        }
    }
}
