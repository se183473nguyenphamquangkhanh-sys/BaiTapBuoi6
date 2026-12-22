using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using DAL.Models;

namespace DAL
{
    public class SinhVienDAL
    {
        // Lấy toàn bộ danh sách sinh viên
        public List<Student> GetAll()
        {
            using var db = new AppDbContext();
            return db.Students.ToList();
        }

        // Tìm sinh viên theo Id
        public Student? GetById(int id)
        {
            using var db = new AppDbContext();
            return db.Students.Find(id);
        }

        // Lọc sinh viên theo mức điểm tối thiểu (LINQ)
        public List<Student> GetByMinScore(double minScore)
        {
            using var db = new AppDbContext();
            return db.Students
                .Where(s => s.Score >= minScore)
                .OrderByDescending(s => s.Score)
                .ToList();
        }

        // Thêm sinh viên
        public void Add(Student sv)
        {
            using var db = new AppDbContext();
            db.Students.Add(sv);
            db.SaveChanges();
        }

        // Sửa sinh viên
        public void Update(Student sv)
        {
            using var db = new AppDbContext();
            db.Students.Update(sv);
            db.SaveChanges();
        }

        // Xóa sinh viên
        public void Delete(int id)
        {
            using var db = new AppDbContext();
            var sv = db.Students.Find(id);
            if (sv != null)
            {
                db.Students.Remove(sv);
                db.SaveChanges();
            }
        }
    }
}
