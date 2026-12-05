
using System;

namespace QuanLyQuanTrang.DAL
{
    public static class MatKhau
    {
        #region Method/Function

        public static bool Kiem(string hash, string matKhau)
        {
            if (String.IsNullOrWhiteSpace(hash) ||
                String.IsNullOrEmpty(matKhau))
            {
                return false;
            }

            return BCrypt.Net.BCrypt.Verify(matKhau, hash);
        }

        #endregion
    }
}
