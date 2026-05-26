using System;
using System.Collections.Generic;
using System.Text;

namespace Pbo_TugasTatapMuka
{
    public class Supplier
    {
        public int id { get; set; }
        public string nama {  get; set; }

        public string alamat {  get; set; }

        public string no_hp { get; set; }

        public Supplier(int id, string nama, string alamat, string no_hp)
        {
            this.id = id;
            this.nama = nama;
            this.alamat = alamat;
            this.no_hp = no_hp;
        }
    }
}
