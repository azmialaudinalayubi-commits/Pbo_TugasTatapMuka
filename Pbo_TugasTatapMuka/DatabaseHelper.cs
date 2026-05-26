using System;
using System.Collections.Generic;
using System.Text;
using Npgsql;

namespace Pbo_TugasTatapMuka
{
    public class DatabaseHelper
    {
        private string ConnString = "Host = localhost; Port=5432; Username=postgres; Password=Alen12345678; Database=Pbo_Koneksi";

        //READ
        public List<Supplier> GetAllSupplier()
        {
            List<Supplier> list = new List<Supplier>();

            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();

            string query = "SELECT idsupplier, namasupplier, alamat, no_hp FROM Supplier ";
            using var cmd = new NpgsqlCommand(query, conn);

            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Supplier supplier = new Supplier
                    (
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.GetString(3)
                    );


                    list.Add(supplier);
                }

                return list;
            }
        }


        //CREATE

        public bool AddSupplier(Supplier supplier)
        {
            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();
            string query = "INSERT INTO supplier (namasupplier,alamat,no_hp) VALUES (@nama, @alamat, @no_hp)";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("nama", supplier.nama);
            cmd.Parameters.AddWithValue("alamat", supplier.alamat);
            cmd.Parameters.AddWithValue("no_hp", supplier.no_hp);
            int hasil = cmd.ExecuteNonQuery();
            return hasil > 0;
        }

        //UPDATE
        public bool UpdateSupplier(Supplier supplier)
        {
            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();
            string query = "UPDATE supplier SET namasupplier = @nama, alamat = @alamat, no_hp = @no_hp WHERE idsupplier = @id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("nama", supplier.nama);
            cmd.Parameters.AddWithValue("alamat", supplier.alamat);
            cmd.Parameters.AddWithValue("no_hp", supplier.no_hp);
            cmd.Parameters.AddWithValue("id", supplier.id);
            int hasil = cmd.ExecuteNonQuery();
            return  hasil > 0 ;
        }

        //DELETE
        public bool DeleteSupplier(Supplier supplier) 
        {
            using var conn = new NpgsqlConnection(ConnString);
            conn.Open();
            string query = "DELETE FROM supplier WHERE idsupplier = @id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("id", supplier.id);
            int hasil = cmd.ExecuteNonQuery();
            return hasil > 0 ;

        }
    }
}
