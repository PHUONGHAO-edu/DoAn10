namespace GUI
{
    partial class BaoCao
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
            this.btnThongKe = new System.Windows.Forms.Button();
            this.btnDanhSachKhenThuong = new System.Windows.Forms.Button();
            this.btnDanhSachDangVien = new System.Windows.Forms.Button();
            this.btnDanhSachCanBo = new System.Windows.Forms.Button();
            this.dgvBaoCao = new System.Windows.Forms.DataGridView();
            this.lblTieuDe = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).BeginInit();
            this.SuspendLayout();
            // 
            // btnThongKe
            // 
            this.btnThongKe.BackColor = System.Drawing.Color.Coral;
            this.btnThongKe.Location = new System.Drawing.Point(544, 72);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(124, 71);
            this.btnThongKe.TabIndex = 0;
            this.btnThongKe.Text = "Thống kê Đảng phí";
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnBaoCaoDangPhi_Click);
            // 
            // btnDanhSachKhenThuong
            // 
            this.btnDanhSachKhenThuong.BackColor = System.Drawing.Color.Coral;
            this.btnDanhSachKhenThuong.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnDanhSachKhenThuong.Location = new System.Drawing.Point(43, 72);
            this.btnDanhSachKhenThuong.Name = "btnDanhSachKhenThuong";
            this.btnDanhSachKhenThuong.Size = new System.Drawing.Size(124, 71);
            this.btnDanhSachKhenThuong.TabIndex = 1;
            this.btnDanhSachKhenThuong.Text = "Danh sách Khen thưởng";
            this.btnDanhSachKhenThuong.UseVisualStyleBackColor = false;
            this.btnDanhSachKhenThuong.Click += new System.EventHandler(this.btnBaoCaoKhenThuong_Click);
            // 
            // btnDanhSachDangVien
            // 
            this.btnDanhSachDangVien.BackColor = System.Drawing.Color.Coral;
            this.btnDanhSachDangVien.Location = new System.Drawing.Point(380, 72);
            this.btnDanhSachDangVien.Name = "btnDanhSachDangVien";
            this.btnDanhSachDangVien.Size = new System.Drawing.Size(124, 71);
            this.btnDanhSachDangVien.TabIndex = 2;
            this.btnDanhSachDangVien.Text = "Danh sách Đảng viên";
            this.btnDanhSachDangVien.UseVisualStyleBackColor = false;
            this.btnDanhSachDangVien.Click += new System.EventHandler(this.btnBaoCaoDangVien_Click);
            // 
            // btnDanhSachCanBo
            // 
            this.btnDanhSachCanBo.BackColor = System.Drawing.Color.Coral;
            this.btnDanhSachCanBo.Location = new System.Drawing.Point(205, 72);
            this.btnDanhSachCanBo.Name = "btnDanhSachCanBo";
            this.btnDanhSachCanBo.Size = new System.Drawing.Size(124, 71);
            this.btnDanhSachCanBo.TabIndex = 3;
            this.btnDanhSachCanBo.Text = "Danh sách Cán bộ";
            this.btnDanhSachCanBo.UseVisualStyleBackColor = false;
            this.btnDanhSachCanBo.Click += new System.EventHandler(this.btnBaoCaoCanBo_Click);
            // 
            // dgvBaoCao
            // 
            this.dgvBaoCao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBaoCao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBaoCao.Location = new System.Drawing.Point(43, 201);
            this.dgvBaoCao.Name = "dgvBaoCao";
            this.dgvBaoCao.Size = new System.Drawing.Size(625, 237);
            this.dgvBaoCao.TabIndex = 4;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.Red;
            this.lblTieuDe.Location = new System.Drawing.Point(40, 9);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(211, 26);
            this.lblTieuDe.TabIndex = 5;
            this.lblTieuDe.Text = "Thống kê Đảng phí";
            // 
            // BaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.dgvBaoCao);
            this.Controls.Add(this.btnDanhSachCanBo);
            this.Controls.Add(this.btnDanhSachDangVien);
            this.Controls.Add(this.btnDanhSachKhenThuong);
            this.Controls.Add(this.btnThongKe);
            this.Name = "BaoCao";
            this.Text = "Báo Cáo Thống Kê";
            this.Load += new System.EventHandler(this.BaoCao_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnDanhSachKhenThuong;
        private System.Windows.Forms.Button btnDanhSachDangVien;
        private System.Windows.Forms.Button btnDanhSachCanBo;
        private System.Windows.Forms.DataGridView dgvBaoCao;
        private System.Windows.Forms.Label lblTieuDe;
    }
}