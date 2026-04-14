using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassdanObject_6511_Pemrograman
{
    internal class Dosen
    {
        public string nik { get; set; }
        public string nama { get; set; }

        public void mengajar()
        {
            Console.WriteLine("{0} Mengajar Kalkulus", nama);
        }

        public void menulis()
        {
            Console.WriteLine("{0} Menulis Riset", nama);
        }
    }
}
