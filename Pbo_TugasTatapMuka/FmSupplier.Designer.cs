namespace Pbo_TugasTatapMuka
{
    partial class FmSupplier
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            LbSupplier = new Label();
            BtnSimpan = new Button();
            Lbnama = new Label();
            Tbnama = new TextBox();
            Lbalamat = new Label();
            Tbalamat = new TextBox();
            Lbno_hp = new Label();
            Tbno_hp = new TextBox();
            SuspendLayout();
            // 
            // LbSupplier
            // 
            LbSupplier.AutoSize = true;
            LbSupplier.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LbSupplier.ForeColor = SystemColors.ButtonHighlight;
            LbSupplier.Location = new Point(23, 22);
            LbSupplier.Name = "LbSupplier";
            LbSupplier.Size = new Size(240, 31);
            LbSupplier.TabIndex = 0;
            LbSupplier.Text = "Tambah/EditSupplier";
            // 
            // BtnSimpan
            // 
            BtnSimpan.Location = new Point(329, 384);
            BtnSimpan.Name = "BtnSimpan";
            BtnSimpan.Size = new Size(94, 29);
            BtnSimpan.TabIndex = 1;
            BtnSimpan.Text = "Simpan";
            BtnSimpan.UseVisualStyleBackColor = true;
            BtnSimpan.Click += BtnSimpan_Click;
            // 
            // Lbnama
            // 
            Lbnama.AutoSize = true;
            Lbnama.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbnama.ForeColor = SystemColors.ButtonHighlight;
            Lbnama.Location = new Point(23, 79);
            Lbnama.Name = "Lbnama";
            Lbnama.Size = new Size(73, 31);
            Lbnama.TabIndex = 2;
            Lbnama.Text = "nama";
            // 
            // Tbnama
            // 
            Tbnama.Location = new Point(23, 113);
            Tbnama.Name = "Tbnama";
            Tbnama.Size = new Size(208, 27);
            Tbnama.TabIndex = 3;
            // 
            // Lbalamat
            // 
            Lbalamat.AutoSize = true;
            Lbalamat.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbalamat.ForeColor = SystemColors.ButtonHighlight;
            Lbalamat.Location = new Point(23, 174);
            Lbalamat.Name = "Lbalamat";
            Lbalamat.Size = new Size(87, 31);
            Lbalamat.TabIndex = 4;
            Lbalamat.Text = "alamat";
            // 
            // Tbalamat
            // 
            Tbalamat.Location = new Point(23, 208);
            Tbalamat.Name = "Tbalamat";
            Tbalamat.Size = new Size(208, 27);
            Tbalamat.TabIndex = 5;
            // 
            // Lbno_hp
            // 
            Lbno_hp.AutoSize = true;
            Lbno_hp.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbno_hp.ForeColor = SystemColors.ButtonHighlight;
            Lbno_hp.Location = new Point(23, 261);
            Lbno_hp.Name = "Lbno_hp";
            Lbno_hp.Size = new Size(80, 31);
            Lbno_hp.TabIndex = 6;
            Lbno_hp.Text = "no_hp";
            // 
            // Tbno_hp
            // 
            Tbno_hp.Location = new Point(23, 295);
            Tbno_hp.Name = "Tbno_hp";
            Tbno_hp.Size = new Size(208, 27);
            Tbno_hp.TabIndex = 7;
            // 
            // FmSupplier
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(800, 450);
            Controls.Add(Tbno_hp);
            Controls.Add(Lbno_hp);
            Controls.Add(Tbalamat);
            Controls.Add(Lbalamat);
            Controls.Add(Tbnama);
            Controls.Add(Lbnama);
            Controls.Add(BtnSimpan);
            Controls.Add(LbSupplier);
            Name = "FmSupplier";
            Text = "FmSupplier";
            Load += FmSupplier_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LbSupplier;
        private Button BtnSimpan;
        private Label Lbnama;
        private TextBox Tbnama;
        private Label Lbalamat;
        private TextBox Tbalamat;
        private Label Lbno_hp;
        private TextBox Tbno_hp;
    }
}