using net.Models;
using System.Collections.Generic;
using System.Linq;

namespace net.Repositories
{
    public class SinhVienRepository : ISinhVienRepository
    {
        private static List<SinhVien> _sinhViens = new List<SinhVien>();

        public IEnumerable<SinhVien> GetAll()
        {
            return _sinhViens;
        }
        

        public SinhVien GetById(int mssv)
        {
            return _sinhViens.FirstOrDefault(sv => sv.mssv == mssv);
        }

        public void Add(SinhVien sv)
        {
            _sinhViens.Add(sv);
        }

        public void Update(SinhVien sv)
        {
            var existing = GetById(sv.mssv);
            if (existing != null)
            {
                existing.namesv = sv.namesv;
                existing.lop_id = sv.lop_id;
            }
        }

        public void Delete(int mssv)
        {
            var sv = GetById(mssv);
            if (sv != null)
            {
                _sinhViens.Remove(sv);
            }
        }
    }
}