using System;
using System.Collections.Generic;
using System.Text;
using DAL;
using DAL.Models;

namespace BLL
{
    public class SinhVienBLL
    {
        private readonly SinhVienDAL sinhVienDAL = new SinhVienDAL();

        // Lấy toàn bộ danh sách
        public List<Student> GetAll()
        {
            return sinhVienDAL.GetAll();
        }

        // Lọc sinh viên đạt (quy tắc nghiệp vụ: điểm >= 5.0)
        public List<Student> GetPassedStudents()
        {
            return sinhVienDAL.GetByMinScore(5.0);
        }

        // Thêm sinh viên (validate đầy đủ)
        public void Add(string fullName, string scoreText)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new Exception("Họ tên không được để trống!");

            if (!double.TryParse(scoreText, out double score) || score < 0 || score > 10)
                throw new Exception("Điểm phải là số từ 0 đến 10!");

            Student sv = new Student
            {
                FullName = fullName.Trim(),
                Score = score
            };

            sinhVienDAL.Add(sv);
        }

        // Sửa sinh viên (validate đầy đủ)
        public void Update(int id, string fullName, string scoreText)
        {
            if (id <= 0)
                throw new Exception("Vui lòng chọn một sinh viên trên bảng để sửa!");

            var sv = sinhVienDAL.GetById(id);
            if (sv == null)
                throw new Exception("Không tìm thấy sinh viên cần sửa!");

            if (string.IsNullOrWhiteSpace(fullName))
                throw new Exception("Họ tên không được để trống!");

            if (!double.TryParse(scoreText, out double score) || score < 0 || score > 10)
                throw new Exception("Điểm phải là số từ 0 đến 10!");

            sv.FullName = fullName.Trim();
            sv.Score = score;

            sinhVienDAL.Update(sv);
        }

        // Xóa sinh viên (validate đầy đủ)
        public void Delete(int id)
        {
            if (id <= 0)
                throw new Exception("Vui lòng chọn một sinh viên trên bảng để xóa!");

            var sv = sinhVienDAL.GetById(id);
            if (sv == null)
                throw new Exception("Không tìm thấy sinh viên cần xóa!");

            sinhVienDAL.Delete(id);
        }
    }
}
