namespace Pbo_TugasTatapMuka
{
    public partial class FmDashboard : Form
    {
        private DatabaseHelper dbHelper;
        private List<Supplier> supplier;
        private Supplier selectedsupplier;
        public FmDashboard()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            LoadData();
            LbJudul.Text = "Dashboard Supplier";
        }

        public FmDashboard(Supplier supplier)
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();

            if (supplier != null)
            {
                this.selectedsupplier = supplier;
                
            }
        }

        private void LoadData()
        {
            
            DgvSupplier.DataSource = dbHelper.GetAllSupplier();
        }

        private void FmDashboard_Load(object sender, EventArgs e)
        {

        }

        private void BtnTambah_Click(object sender, EventArgs e)
        {
            FmSupplier form = new FmSupplier();
            form.ShowDialog();
            LoadData();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if(selectedsupplier != null) 
            {
                FmSupplier form = new FmSupplier(selectedsupplier);
                form.ShowDialog();
                LoadData();
            }
            else
            {
                MessageBox.Show("Pilih data yang ingin diedit.");
            }
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            if (selectedsupplier != null)
            {
                DialogResult result = MessageBox.Show("Apakah anda yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes) ;
                {
                    bool berhasil = dbHelper.DeleteSupplier(selectedsupplier);
                    if(berhasil )
                    {
                        MessageBox.Show("Data berhasil dihapus!");
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Gagal menghapus data.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Pilih data yang ingin dihapus");
            }
        }

        private void DgvSupplier_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == 0) return;

            Supplier supplier = (Supplier)DgvSupplier.Rows[e.RowIndex].DataBoundItem;
            selectedsupplier = supplier;
            string columnName = DgvSupplier.Columns[e.ColumnIndex].Name;

            //Edit
            if (columnName == "Edit")
            {
                FmSupplier form = new FmSupplier(selectedsupplier);
                form.ShowDialog();
                LoadData();
            }

            //hapus
            else if (columnName == "Hapus")
            {
                DialogResult result = MessageBox.Show("Apakah Anda yakin ingin mengahapus data ini?", "konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    bool berhasil = dbHelper.DeleteSupplier(supplier);
                    if (berhasil)
                    {
                        MessageBox.Show("Data berhasil dihapus!");
                        LoadData();

                    }
                    else
                    {
                        MessageBox.Show("Gagal menghapus data");
                    }
                }
            }

        }
    }
}
