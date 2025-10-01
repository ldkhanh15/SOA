using net.Models;
using System.Collections.Generic;

namespace net.Services
{
    public interface ISinhVienService
    {
        IEnumerable<SinhVien> GetAll();
        SinhVien GetById(int mssv);
        void Add(SinhVien sv);
        void Update(SinhVien sv);
        void Delete(int mssv);
    }
}