using System;

namespace QuanLyQuanCaPhe.Functions
{
    // Lỗi vi phạm quy tắc nghiệp vụ: thông báo cho người dùng bằng MessageBox cảnh báo.
    // Các lỗi khác (mất kết nối CSDL, lỗi lập trình...) vẫn là Exception thường và hiện là "Lỗi hệ thống".
    internal class BusinessException : Exception
    {
        public BusinessException(string message) : base(message)
        {
        }
    }
}
