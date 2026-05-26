namespace Pbo_TugasTatapMuka
{
    partial class FmDashboard
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DgvSupplier = new DataGridView();
            Column4 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            LbJudul = new Label();
            BtnTambah = new Button();
            BtnEdit = new Button();
            BtnHapus = new Button();
            ((System.ComponentModel.ISupportInitialize)DgvSupplier).BeginInit();
            SuspendLayout();
            // 
            // DgvSupplier
            // 
            DgvSupplier.BackgroundColor = SystemColors.ButtonFace;
            DgvSupplier.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvSupplier.Columns.AddRange(new DataGridViewColumn[] { Column4, Column1, Column2, Column3 });
            DgvSupplier.Location = new Point(204, 102);
            DgvSupplier.Name = "DgvSupplier";
            DgvSupplier.RowHeadersWidth = 51;
            DgvSupplier.Size = new Size(549, 287);
            DgvSupplier.TabIndex = 0;
            DgvSupplier.CellClick += DgvSupplier_CellClick;
            // 
            // Column4
            // 
            Column4.DataPropertyName = "id";
            Column4.HeaderText = "id";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // Column1
            // 
            Column1.DataPropertyName = "nama";
            Column1.HeaderText = "nama";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.DataPropertyName = "alamat";
            Column2.HeaderText = "alamat";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.DataPropertyName = "no_hp";
            Column3.HeaderText = "no_hp";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // LbJudul
            // 
            LbJudul.AutoSize = true;
            LbJudul.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LbJudul.ForeColor = SystemColors.ButtonHighlight;
            LbJudul.Location = new Point(26, 25);
            LbJudul.Name = "LbJudul";
            LbJudul.Size = new Size(130, 31);
            LbJudul.TabIndex = 1;
            LbJudul.Text = "Dashboard";
            // 
            // BtnTambah
            // 
            BtnTambah.Location = new Point(26, 132);
            BtnTambah.Name = "BtnTambah";
            BtnTambah.Size = new Size(94, 29);
            BtnTambah.TabIndex = 2;
            BtnTambah.Text = "Tambah";
            BtnTambah.UseVisualStyleBackColor = true;
            BtnTambah.Click += BtnTambah_Click;
            // 
            // BtnEdit
            // 
            BtnEdit.Location = new Point(26, 239);
            BtnEdit.Name = "BtnEdit";
            BtnEdit.Size = new Size(94, 29);
            BtnEdit.TabIndex = 3;
            BtnEdit.Text = "Edit";
            BtnEdit.UseVisualStyleBackColor = true;
            BtnEdit.Click += BtnEdit_Click;
            // 
            // BtnHapus
            // 
            BtnHapus.Location = new Point(26, 341);
            BtnHapus.Name = "BtnHapus";
            BtnHapus.Size = new Size(94, 29);
            BtnHapus.TabIndex = 4;
            BtnHapus.Text = "Hapus";
            BtnHapus.UseVisualStyleBackColor = true;
            BtnHapus.Click += BtnHapus_Click;
            // 
            // FmDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(800, 450);
            Controls.Add(BtnHapus);
            Controls.Add(BtnEdit);
            Controls.Add(BtnTambah);
            Controls.Add(LbJudul);
            Controls.Add(DgvSupplier);
            Name = "FmDashboard";
            Text = "DashBoard";
            Load += FmDashboard_Load;
            ((System.ComponentModel.ISupportInitialize)DgvSupplier).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView DgvSupplier;
        private Label LbJudul;
        private Button BtnTambah;
        private Button BtnEdit;
        private Button BtnHapus;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
    }
}
