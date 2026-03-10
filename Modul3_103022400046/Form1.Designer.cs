namespace Modul3_103022400046
{
    partial class Form1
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
            cbxSatuanAwal = new ComboBox();
            cbxSautanAkhir = new ComboBox();
            lblSatuanAwal = new Label();
            lblSatuanAkhir = new Label();
            lblNilaiAwal = new Label();
            lblNilaiAkhir = new Label();
            txtNilaiAwal = new TextBox();
            txtNilaiAkhir = new TextBox();
            btnConvert = new Button();
            SuspendLayout();
            // 
            // cbxSatuanAwal
            // 
            cbxSatuanAwal.FormattingEnabled = true;
            cbxSatuanAwal.Items.AddRange(new object[] { "Celcius,Fahrenheitm,Kelvin,Reamur" });
            cbxSatuanAwal.Location = new Point(124, 163);
            cbxSatuanAwal.Name = "cbxSatuanAwal";
            cbxSatuanAwal.Size = new Size(151, 28);
            cbxSatuanAwal.TabIndex = 0;
            // 
            // cbxSautanAkhir
            // 
            cbxSautanAkhir.FormattingEnabled = true;
            cbxSautanAkhir.Items.AddRange(new object[] { "Celcius,Fahrenheitm,Kelvin,Reamur" });
            cbxSautanAkhir.Location = new Point(124, 241);
            cbxSautanAkhir.Name = "cbxSautanAkhir";
            cbxSautanAkhir.Size = new Size(151, 28);
            cbxSautanAkhir.TabIndex = 1;
            // 
            // lblSatuanAwal
            // 
            lblSatuanAwal.AutoSize = true;
            lblSatuanAwal.Location = new Point(124, 140);
            lblSatuanAwal.Name = "lblSatuanAwal";
            lblSatuanAwal.Size = new Size(91, 20);
            lblSatuanAwal.TabIndex = 2;
            lblSatuanAwal.Text = "Satuan Awal";
            // 
            // lblSatuanAkhir
            // 
            lblSatuanAkhir.AutoSize = true;
            lblSatuanAkhir.Location = new Point(124, 218);
            lblSatuanAkhir.Name = "lblSatuanAkhir";
            lblSatuanAkhir.Size = new Size(92, 20);
            lblSatuanAkhir.TabIndex = 3;
            lblSatuanAkhir.Text = "Satuan Akhir";
            // 
            // lblNilaiAwal
            // 
            lblNilaiAwal.AutoSize = true;
            lblNilaiAwal.Location = new Point(341, 141);
            lblNilaiAwal.Name = "lblNilaiAwal";
            lblNilaiAwal.Size = new Size(77, 20);
            lblNilaiAwal.TabIndex = 4;
            lblNilaiAwal.Text = "Nilai Awal";
            // 
            // lblNilaiAkhir
            // 
            lblNilaiAkhir.AutoSize = true;
            lblNilaiAkhir.Location = new Point(341, 218);
            lblNilaiAkhir.Name = "lblNilaiAkhir";
            lblNilaiAkhir.Size = new Size(78, 20);
            lblNilaiAkhir.TabIndex = 5;
            lblNilaiAkhir.Text = "Nilai Akhir";
            // 
            // txtNilaiAwal
            // 
            txtNilaiAwal.Location = new Point(341, 164);
            txtNilaiAwal.Name = "txtNilaiAwal";
            txtNilaiAwal.ReadOnly = true;
            txtNilaiAwal.Size = new Size(347, 27);
            txtNilaiAwal.TabIndex = 6;
            // 
            // txtNilaiAkhir
            // 
            txtNilaiAkhir.Location = new Point(341, 242);
            txtNilaiAkhir.Name = "txtNilaiAkhir";
            txtNilaiAkhir.ReadOnly = true;
            txtNilaiAkhir.Size = new Size(347, 27);
            txtNilaiAkhir.TabIndex = 7;
            // 
            // btnConvert
            // 
            btnConvert.Location = new Point(594, 287);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(94, 29);
            btnConvert.TabIndex = 8;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnConvert);
            Controls.Add(txtNilaiAkhir);
            Controls.Add(txtNilaiAwal);
            Controls.Add(lblNilaiAkhir);
            Controls.Add(lblNilaiAwal);
            Controls.Add(lblSatuanAkhir);
            Controls.Add(lblSatuanAwal);
            Controls.Add(cbxSautanAkhir);
            Controls.Add(cbxSatuanAwal);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbxSatuanAwal;
        private ComboBox cbxSautanAkhir;
        private Label lblSatuanAwal;
        private Label lblSatuanAkhir;
        private Label lblNilaiAwal;
        private Label lblNilaiAkhir;
        private TextBox txtNilaiAwal;
        private TextBox txtNilaiAkhir;
        private Button btnConvert;
    }
}
