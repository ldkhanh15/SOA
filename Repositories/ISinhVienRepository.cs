using net.Models;
using System.Collections.Generic;

namespace net.Repositories
{
    public interface ISinhVienRepository
    {
        IEnumerable<SinhVien> GetAll();
        SinhVien GetById(int mssv);
        void Add(SinhVien sv);
        void Update(SinhVien sv);
        void Delete(int mssv);
    }
}