using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyQuanTrang.DAL
{
    // Mục đích: Lớp truy cập SQL Server dùng chung; mọi lệnh dùng tham số, không ghép chuỗi. Người lập: Nhóm.
    public static class SqlHelper
    {
        #region Method/Function
        // Created by Nhóm - 05/12/2026: Tạo tham số, null chuyển thành DBNull.
        public static SqlParameter P(string ten, object giaTri) { return new SqlParameter(ten, giaTri ?? DBNull.Value); }
        // Created by Nhóm - 05/12/2026: Tham số OUTPUT kiểu int.
        public static SqlParameter RaInt(string ten) { return new SqlParameter(ten, SqlDbType.Int) { Direction = ParameterDirection.Output }; }
        // Created by Nhóm - 05/12/2026: Tham số bảng (table-valued) cho SP.
        public static SqlParameter Bang(string ten, string kieu, DataTable dt) { return new SqlParameter(ten, SqlDbType.Structured) { TypeName = kieu, Value = dt }; }
        // Created by Nhóm - 05/12/2026: Chạy SELECT, trả DataTable.
        public static DataTable Doc(string sql, params SqlParameter[] ps) { return Chay(sql, CommandType.Text, ps); }
        // Created by Nhóm - 05/12/2026: Chạy INSERT/UPDATE/DELETE, trả số dòng bị tác động.
        public static int Ghi(string sql, params SqlParameter[] ps)
        {
            try
            {
                using (var cn = new SqlConnection(CauHinh.ChuoiKetNoi)) using (var cm = new SqlCommand(sql, cn))
                { cm.Parameters.AddRange(ps); cn.Open(); return cm.ExecuteNonQuery(); }
            }
            catch (SqlException ex) { throw Dich(ex); }
        }
        // Created by Nhóm - 05/12/2026: Gọi stored procedure có thể trả bảng kết quả.
        public static DataTable GoiSp(string sp, params SqlParameter[] ps) { return Chay(sp, CommandType.StoredProcedure, ps); }
        // Created by Nhóm - 05/12/2026: Nhiều lệnh trong một giao dịch; lỗi thì hoàn tác toàn bộ.
        public static void GiaoDich(Action<SqlConnection, SqlTransaction> viec)
        {
            try
            {
                using (var cn = new SqlConnection(CauHinh.ChuoiKetNoi))
                {
                    cn.Open();
                    using (var tx = cn.BeginTransaction())
                    {
                        try { viec(cn, tx); tx.Commit(); }
                        catch { tx.Rollback(); throw; }
                    }
                }
            }
            catch (SqlException ex) { throw Dich(ex); }
        }
        // Created by Nhóm - 05/12/2026: Chạy một lệnh trong giao dịch đã mở.
        public static int GhiTrong(SqlConnection cn, SqlTransaction tx, string sql, params SqlParameter[] ps)
        {
            using (var cm = new SqlCommand(sql, cn, tx)) { cm.Parameters.AddRange(ps); return cm.ExecuteNonQuery(); }
        }
        private static DataTable Chay(string lenh, CommandType loai, SqlParameter[] ps)
        {
            try
            {
                using (var cn = new SqlConnection(CauHinh.ChuoiKetNoi)) using (var cm = new SqlCommand(lenh, cn) { CommandType = loai })
                {
                    cm.Parameters.AddRange(ps);
                    var dt = new DataTable();
                    using (var da = new SqlDataAdapter(cm)) da.Fill(dt);
                    return dt;
                }
            }
            catch (SqlException ex) { throw Dich(ex); }
        }
        // Created by Nhóm - 05/12/2026: Đổi SqlException thành thông báo tiếng Việt kèm mã lỗi (THROW 60xxx của SP giữ nguyên nội dung).
        public static Exception Dich(SqlException ex)
        {
            if (ex.Number == 0 || ex.Number == -1 || ex.Number == 53 || ex.Number == 2 || ex.Number == 40) return new InvalidOperationException("Không kết nối được SQL Server. Kiểm tra Data Source và quyền đăng nhập trong App.config. Chi tiết: " + ex.Message, ex);
            if (ex.Number == 547) return new InvalidOperationException("Dữ liệu đang được sử dụng hoặc vi phạm ràng buộc (lỗi 547): " + ex.Message, ex);
            if (ex.Number == 2627 || ex.Number == 2601) return new InvalidOperationException("Mã đã tồn tại (lỗi " + ex.Number + ").", ex);
            return new InvalidOperationException("[" + ex.Number + "] " + ex.Message, ex);
        }
        #endregion
    }
}
