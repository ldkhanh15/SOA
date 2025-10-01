using net.Models;
using net.Repositories;
using System.Collections.Generic;

namespace net.Services
{
    public class SinhVienService : ISinhVienService
    {
        private readonly ISinhVienRepository _repo;

        public SinhVienService(ISinhVienRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<SinhVien> GetAll()
        {
            return _repo.GetAll();
        }

        public SinhVien GetById(int mssv)
        {
            return _repo.GetById(mssv);
        }

        public void Add(SinhVien sv)
        {
            _repo.Add(sv);
        }

        public void Update(SinhVien sv)
        {
            _repo.Update(sv);
        }

        public void Delete(int mssv)
        {
            _repo.Delete(mssv);
        }
    }
}