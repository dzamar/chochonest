using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChochoNest.Models
{
    public class TransaksiModel
    {
        public int IdTransaksi { get; set; }
        public DateTime TanggalTransaksi { get; set; }
        public int IdUser { get; set; }
        public string? Username { get; set; }
        public int IdMetodePembayaran { get; set; }
        public string? MetodePembayaran { get; set; }
        public int TotalBayar { get; set; }
        public List<DetailTransaksi> ListDetail { get; set; } = new List<DetailTransaksi>();
    }

    public class DetailTransaksi
    {
        public int IdDetailTransaksi { get; set; }
        public int IdTransaksi { get; set; }
        public int IdProduk { get; set; }
        public string? NamaProduk { get; set; }
        public int HargaSatuan { get; set; }
        public int JumlahBeli { get; set; }
        public int Subtotal { get; set; }
    }
}
