using Microsoft.AspNetCore.Mvc;
using net.Models;
using net.Services;
using System.Collections.Generic;

namespace net.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SVController : ControllerBase
    {
        private readonly ISinhVienService _service;

        public SVController(ISinhVienService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<IEnumerable<SinhVien>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{mssv}")]
        public ActionResult<SinhVien> GetById(int mssv)
        {
            var sv = _service.GetById(mssv);
            if (sv == null) return NotFound();
            return Ok(sv);
        }

        [HttpPost]
        public IActionResult Add([FromBody] SinhVien sv)
        {
            _service.Add(sv);
            return CreatedAtAction(nameof(GetById), new { mssv = sv.mssv }, sv);
        }

        [HttpPut("{mssv}")]
        public IActionResult Update(int mssv, [FromBody] SinhVien sv)
        {
            if (mssv != sv.mssv) return BadRequest();
            _service.Update(sv);
            return NoContent();
        }

        [HttpDelete("{mssv}")]
        public IActionResult Delete(int mssv)
        {
            _service.Delete(mssv);
            return NoContent();
        }
    }
}
