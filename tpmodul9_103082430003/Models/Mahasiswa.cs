using System.Xml.Linq;

namespace tpmodul9_103082430003.Models
{
    public class Mahasiswa
    {
        private string _nama { get; set; }
        private string _nim {  get; set; }

        public string Nama
        {
            get => _nama;
            set => _nama = value;
        }

        public string Nim
        {
            get => _nim;
            set => _nim = value;
        }
        public Mahasiswa() { }
        public Mahasiswa(string nama, string nim)
        {
            this.Nama = nama;
            this.Nim = nim;
        }


    }
}
