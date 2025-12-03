using ChochoNest.Database;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;

namespace ChochoNest.Models
{
    public class TransaksiContext
    {
        private DbContext _dbContext;

        public TransaksiContext()
        {
            _dbContext = new DbContext();
        }

        public List<TransaksiModel> GetRiwayatTransaksi(int? userId = null)
        {
            List<TransaksiModel> transaksis = new List<TransaksiModel>();

            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(_dbContext.connStr))
                {
                    conn.Open();

                    string query = @"
                        SELECT
                            t.id_transaksi,
                            t.tanggal_transaksi,
                            t.id_user,
                            u.username,
                            t.id_metode_pembayaran,
                            mp.nama AS metode_pembayaran_nama,
                            dt.id_detail_transaksi,
                            dt.id_produk,
                            p.nama_produk,
                            p.harga AS harga_satuan,
                            dt.jumlah_beli,
                            dt.jumlah_pembayaran
                        FROM
                            transaksi t
                        JOIN
                            ""user"" u ON t.id_user = u.id_user
                        JOIN
                            metode_pembayaran mp ON t.id_metode_pembayaran = mp.id
                        JOIN
                            detail_transaksi dt ON t.id_transaksi = dt.id_transaksi
                        JOIN
                            produk p ON dt.id_produk = p.id_produk";

                    if (userId.HasValue)
                    {
                        query += " WHERE t.id_user = @id_user";
                    }

                    query += " ORDER BY t.tanggal_transaksi DESC, t.id_transaksi DESC;";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        if (userId.HasValue)
                        {
                            cmd.Parameters.AddWithValue("@id_user", userId.Value);
                        }

                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            Dictionary<int, TransaksiModel> transaksiMap = new Dictionary<int, TransaksiModel>();

                            while (reader.Read())
                            {
                                int idTransaksi = reader.GetInt32(reader.GetOrdinal("id_transaksi"));

                                if (!transaksiMap.ContainsKey(idTransaksi))
                                {
                                    TransaksiModel transaksi = new TransaksiModel
                                    {
                                        IdTransaksi = idTransaksi,
                                        TanggalTransaksi = reader.GetDateTime(reader.GetOrdinal("tanggal_transaksi")),
                                        IdUser = reader.GetInt32(reader.GetOrdinal("id_user")),
                                        Username = reader.GetString(reader.GetOrdinal("username")),
                                        IdMetodePembayaran = reader.GetInt32(reader.GetOrdinal("id_metode_pembayaran")),
                                        MetodePembayaran = reader.GetString(reader.GetOrdinal("metode_pembayaran_nama")),
                                    };
                                    transaksiMap.Add(idTransaksi, transaksi);
                                    transaksis.Add(transaksi);
                                }

                                TransaksiModel currentTransaksi = transaksiMap[idTransaksi];
                                DetailTransaksi detail = new DetailTransaksi
                                {
                                    IdDetailTransaksi = reader.GetInt32(reader.GetOrdinal("id_detail_transaksi")),
                                    IdProduk = reader.GetInt32(reader.GetOrdinal("id_produk")),
                                    NamaProduk = reader.GetString(reader.GetOrdinal("nama_produk")),
                                    HargaSatuan = reader.GetInt32(reader.GetOrdinal("harga_satuan")),
                                    JumlahBeli = reader.GetInt32(reader.GetOrdinal("jumlah_beli")),
                                    Subtotal = reader.GetInt32(reader.GetOrdinal("jumlah_pembayaran")),
                                    IdTransaksi = idTransaksi
                                };
                                currentTransaksi.ListDetail.Add(detail);
                                currentTransaksi.TotalBayar += detail.Subtotal;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error fetching transaction history: " + ex.Message);
            }

            return transaksis;
        }
    }
}
