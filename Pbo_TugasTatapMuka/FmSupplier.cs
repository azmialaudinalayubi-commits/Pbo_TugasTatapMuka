using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Pbo_TugasTatapMuka
{
    public partial class FmSupplier : Form
    {
        private DatabaseHelper dbHelper;
        private Supplier selectedSupplier;
        public FmSupplier()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            selectedSupplier = null;
        }

        public FmSupplier(Supplier supplier)
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            selectedSupplier = null;

            if (supplier != null)
            {
                selectedSupplier = supplier;
                Tbnama.Text = supplier.nama;
                Tbalamat.Text = supplier.alamat;
                Tbno_hp.Text = supplier.no_hp.ToString();

            }
        }

        private void FmSupplier_Load(object sender, EventArgs e)
        {

        }

        private void BtnSimpan_Click(object sender, EventArgs e)
        {
            string nama = Tbnama.Text;
            string alamat = Tbalamat.Text;
            string no_hp = Tbno_hp.Text;

            if(selectedSupplier == null)
            {
                Supplier supplier = new Supplier(0,nama,alamat, no_hp);
                bool berhasil = dbHelper.AddSupplier(supplier);

                if (berhasil) 
                {
                    MessageBox.Show("Data berhasil disimpan!");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Data gagal disimpan!");
                }
            }

            else
            {
                selectedSupplier.nama = nama;
                selectedSupplier.alamat = alamat;
                selectedSupplier.no_hp = no_hp;
                bool berhasil = dbHelper.UpdateSupplier(selectedSupplier);
                if (berhasil)
                {
                    MessageBox.Show("Data Berhasil diupdate!");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Data gagal diupdate");
                }
            }
        }
    }
}
