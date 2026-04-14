using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassdanObject_6511_Pemrograman
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dosen dosen1 = new Dosen();
            Dosen dosen2 = new Dosen();

            dosen1.nik = "190302526";
            dosen1.nama = "Novi";

            dosen1.mengajar();
            dosen1.menulis();

            dosen2.nik = "123456789";
            dosen2.nama = "Nova";

            dosen2.mengajar();
            dosen2.menulis();

        }
    }
}
