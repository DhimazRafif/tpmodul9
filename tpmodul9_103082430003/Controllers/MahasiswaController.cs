using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using tpmodul9_103082430003.Models;

namespace tpmodul9_103082430003.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MahasiswaController : ControllerBase
    {
        private static List<Mahasiswa> mhs = new List<Mahasiswa>
        {
            new Mahasiswa("Dhimaz Rafif Hanafi","103082430003"),
            new Mahasiswa("M. Bhanu Fasha Adhigana","103082400002"),
            new Mahasiswa(" Irsyad Sasmoyo Pramudito", "103082400030"),
            new Mahasiswa("Ribhi Rahman", "103082400050")
        };

        [HttpGet]
        public ActionResult<IEnumerable<Mahasiswa>> GetAllMahasiswa()
        {
            return Ok(mhs);
        }

        [HttpGet("{index}")]
        public ActionResult<IEnumerable<Mahasiswa>> GetMahasiswa(int index)
        {
            if (index < 0 || index >= mhs.Count) 
            {
                return NotFound();
            }
            return Ok(mhs[index]);
        }

        [HttpPost]
        public ActionResult<IEnumerable<Mahasiswa>> CreateMahasiswa(Mahasiswa mahasiswa)
        {
            if(string.IsNullOrEmpty(mahasiswa.Nama) || string.IsNullOrEmpty(mahasiswa.Nim))
            {
                return BadRequest("Mohon masukkan Nama dan NIM");
            }

            if (mhs.Any(m=> m.Nim == mahasiswa.Nim))
            {
                return BadRequest("NIM tidak boleh sama");
            }

            mhs.Add(mahasiswa);
            int newIndex = mhs.Count - 1;
            return CreatedAtAction(nameof(GetMahasiswa), new { index = newIndex }, mahasiswa);
        }

        [HttpDelete("{index}")]
        public ActionResult<IEnumerable<Mahasiswa>> DeleteMahasiswa(int index)
        {
            if (index <0 || index >= mhs.Count)
            {
                return NotFound();
            }

            mhs.RemoveAt(index);
            return NoContent();
        }
    }
}
