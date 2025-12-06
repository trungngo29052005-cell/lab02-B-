namespace Lab02_02
{
	partial class frmQLSV
	{
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblFilterFaculty; // KHAI BÁO MỚI (LỌC)
		private System.Windows.Forms.ComboBox cmbFilterFaculty; // KHAI BÁO MỚI (LỌC)
		private System.Windows.Forms.DataGridViewTextBoxColumn colRank; // KHAI BÁO MỚI (HẠNG)

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		private void InitializeComponent()
		{
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.btnDelete = new System.Windows.Forms.Button();
			this.btnUpdate = new System.Windows.Forms.Button();
			this.cmbFaculty = new System.Windows.Forms.ComboBox();
			this.txtAverageScore = new System.Windows.Forms.TextBox();
			this.optFemale = new System.Windows.Forms.RadioButton();
			this.optMale = new System.Windows.Forms.RadioButton();
			this.txtFullName = new System.Windows.Forms.TextBox();
			this.txtStudentID = new System.Windows.Forms.TextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.dgvStudent = new System.Windows.Forms.DataGridView();
			this.colStudentID = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colGender = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colAverageScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colFaculty = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colRank = new System.Windows.Forms.DataGridViewTextBoxColumn(); // ĐÃ THÊM
			this.lblTotalMale = new System.Windows.Forms.Label();
			this.lblTotalFemale = new System.Windows.Forms.Label();
			this.lblFilterFaculty = new System.Windows.Forms.Label(); // ĐÃ THÊM
			this.cmbFilterFaculty = new System.Windows.Forms.ComboBox(); // ĐÃ THÊM
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvStudent)).BeginInit();
			this.SuspendLayout();
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.btnDelete);
			this.groupBox1.Controls.Add(this.btnUpdate);
			this.groupBox1.Controls.Add(this.cmbFaculty);
			this.groupBox1.Controls.Add(this.txtAverageScore);
			this.groupBox1.Controls.Add(this.optFemale);
			this.groupBox1.Controls.Add(this.optMale);
			this.groupBox1.Controls.Add(this.txtFullName);
			this.groupBox1.Controls.Add(this.txtStudentID);
			this.groupBox1.Controls.Add(this.label5);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Location = new System.Drawing.Point(12, 12);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(300, 300);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Thông tin sinh viên";
			// 
			// btnDelete
			// 
			this.btnDelete.Location = new System.Drawing.Point(160, 250);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(100, 30);
			this.btnDelete.TabIndex = 12;
			this.btnDelete.Text = "Xóa";
			this.btnDelete.UseVisualStyleBackColor = true;
			this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
			// 
			// btnUpdate
			// 
			this.btnUpdate.Location = new System.Drawing.Point(40, 250);
			this.btnUpdate.Name = "btnUpdate";
			this.btnUpdate.Size = new System.Drawing.Size(100, 30);
			this.btnUpdate.TabIndex = 11;
			this.btnUpdate.Text = "Thêm/Sửa";
			this.btnUpdate.UseVisualStyleBackColor = true;
			this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
			// 
			// cmbFaculty
			// 
			this.cmbFaculty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbFaculty.FormattingEnabled = true;
			this.cmbFaculty.Items.AddRange(new object[] {
			"QTKD",
			"CNTT",
			"NNA"});
			this.cmbFaculty.Location = new System.Drawing.Point(120, 200);
			this.cmbFaculty.Name = "cmbFaculty";
			this.cmbFaculty.Size = new System.Drawing.Size(140, 24);
			this.cmbFaculty.TabIndex = 10;
			// 
			// txtAverageScore
			// 
			this.txtAverageScore.Location = new System.Drawing.Point(120, 160);
			this.txtAverageScore.Name = "txtAverageScore";
			this.txtAverageScore.Size = new System.Drawing.Size(140, 22);
			this.txtAverageScore.TabIndex = 9;
			// 
			// optFemale
			// 
			this.optFemale.AutoSize = true;
			this.optFemale.Checked = true;
			this.optFemale.Location = new System.Drawing.Point(180, 120);
			this.optFemale.Name = "optFemale";
			this.optFemale.Size = new System.Drawing.Size(51, 21);
			this.optFemale.TabIndex = 8;
			this.optFemale.TabStop = true;
			this.optFemale.Text = "Nữ";
			this.optFemale.UseVisualStyleBackColor = true;
			// 
			// optMale
			// 
			this.optMale.AutoSize = true;
			this.optMale.Location = new System.Drawing.Point(120, 120);
			this.optMale.Name = "optMale";
			this.optMale.Size = new System.Drawing.Size(58, 21);
			this.optMale.TabIndex = 7;
			this.optMale.TabStop = true;
			this.optMale.Text = "Nam";
			this.optMale.UseVisualStyleBackColor = true;
			// 
			// txtFullName
			// 
			this.txtFullName.Location = new System.Drawing.Point(120, 80);
			this.txtFullName.Name = "txtFullName";
			this.txtFullName.Size = new System.Drawing.Size(140, 22);
			this.txtFullName.TabIndex = 6;
			// 
			// txtStudentID
			// 
			this.txtStudentID.Location = new System.Drawing.Point(120, 40);
			this.txtStudentID.Name = "txtStudentID";
			this.txtStudentID.Size = new System.Drawing.Size(140, 22);
			this.txtStudentID.TabIndex = 5;
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(20, 203);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(42, 17);
			this.label5.TabIndex = 4;
			this.label5.Text = "Khoa:";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(20, 163);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(81, 17);
			this.label4.TabIndex = 3;
			this.label4.Text = "Điểm trung bình:";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(20, 122);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(63, 17);
			this.label3.TabIndex = 2;
			this.label3.Text = "Giới tính:";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(20, 83);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(55, 17);
			this.label2.TabIndex = 1;
			this.label2.Text = "Họ tên:";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(20, 43);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(94, 17);
			this.label1.TabIndex = 0;
			this.label1.Text = "Mã sinh viên:";
			// 
			// dgvStudent
			// 
			this.dgvStudent.AllowUserToAddRows = false;
			this.dgvStudent.AllowUserToDeleteRows = false;
			this.dgvStudent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvStudent.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
			this.colStudentID,
			this.colFullName,
			this.colGender,
			this.colAverageScore,
			this.colFaculty,
			this.colRank}); // ĐÃ THÊM colRank
			this.dgvStudent.Location = new System.Drawing.Point(330, 40);
			this.dgvStudent.Name = "dgvStudent";
			this.dgvStudent.RowHeadersWidth = 51;
			this.dgvStudent.RowTemplate.Height = 24;
			this.dgvStudent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvStudent.Size = new System.Drawing.Size(700, 222); // ĐÃ TĂNG CHIỀU RỘNG
			this.dgvStudent.TabIndex = 1;
			this.dgvStudent.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStudent_CellClick);
			// 
			// colStudentID
			// 
			this.colStudentID.HeaderText = "Mã SV";
			this.colStudentID.MinimumWidth = 6;
			this.colStudentID.Name = "colStudentID";
			this.colStudentID.Width = 100;
			// 
			// colFullName
			// 
			this.colFullName.HeaderText = "Họ tên";
			this.colFullName.MinimumWidth = 6;
			this.colFullName.Name = "colFullName";
			this.colFullName.Width = 150;
			// 
			// colGender
			// 
			this.colGender.HeaderText = "Giới tính";
			this.colGender.MinimumWidth = 6;
			this.colGender.Name = "colGender";
			this.colGender.Width = 70;
			// 
			// colAverageScore
			// 
			this.colAverageScore.HeaderText = "Điểm TB";
			this.colAverageScore.MinimumWidth = 6;
			this.colAverageScore.Name = "colAverageScore";
			this.colAverageScore.Width = 70;
			// 
			// colFaculty
			// 
			this.colFaculty.HeaderText = "Khoa";
			this.colFaculty.MinimumWidth = 6;
			this.colFaculty.Name = "colFaculty";
			this.colFaculty.Width = 120;
			// 
			// colRank (ĐÃ THÊM)
			// 
			this.colRank.HeaderText = "Hạng";
			this.colRank.MinimumWidth = 6;
			this.colRank.Name = "colRank";
			this.colRank.Width = 60;
			//
			// lblTotalMale
			// 
			this.lblTotalMale.AutoSize = true;
			this.lblTotalMale.Location = new System.Drawing.Point(330, 275);
			this.lblTotalMale.Name = "lblTotalMale";
			this.lblTotalMale.Size = new System.Drawing.Size(99, 17);
			this.lblTotalMale.TabIndex = 2;
			this.lblTotalMale.Text = "Tổng Nam: 0";
			// 
			// lblTotalFemale
			// 
			this.lblTotalFemale.AutoSize = true;
			this.lblTotalFemale.Location = new System.Drawing.Point(330, 295);
			this.lblTotalFemale.Name = "lblTotalFemale";
			this.lblTotalFemale.Size = new System.Drawing.Size(96, 17);
			this.lblTotalFemale.TabIndex = 3;
			this.lblTotalFemale.Text = "Tổng Nữ: 0";
			// 
			// lblFilterFaculty (ĐÃ THÊM)
			// 
			this.lblFilterFaculty.AutoSize = true;
			this.lblFilterFaculty.Location = new System.Drawing.Point(330, 15);
			this.lblFilterFaculty.Name = "lblFilterFaculty";
			this.lblFilterFaculty.Size = new System.Drawing.Size(81, 17);
			this.lblFilterFaculty.TabIndex = 4;
			this.lblFilterFaculty.Text = "Lọc theo Khoa:";
			// 
			// cmbFilterFaculty (ĐÃ THÊM)
			// 
			this.cmbFilterFaculty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbFilterFaculty.FormattingEnabled = true;
			this.cmbFilterFaculty.Items.AddRange(new object[] {
			"-- Tất cả --",
			"QTKD",
			"CNTT",
			"NNA"});
			this.cmbFilterFaculty.Location = new System.Drawing.Point(420, 12);
			this.cmbFilterFaculty.Name = "cmbFilterFaculty";
			this.cmbFilterFaculty.Size = new System.Drawing.Size(150, 24);
			this.cmbFilterFaculty.TabIndex = 5;
			this.cmbFilterFaculty.SelectedIndexChanged += new System.EventHandler(this.cmbFilterFaculty_SelectedIndexChanged);
			// 
			// frmQLSV
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1050, 330); // ĐÃ TĂNG CHIỀU RỘNG
			this.Controls.Add(this.cmbFilterFaculty);
			this.Controls.Add(this.lblFilterFaculty);
			this.Controls.Add(this.lblTotalFemale);
			this.Controls.Add(this.lblTotalMale);
			this.Controls.Add(this.dgvStudent);
			this.Controls.Add(this.groupBox1);
			this.Name = "frmQLSV";
			this.Text = "Quản lý sinh viên";
			this.Load += new System.EventHandler(this.frmQLSV_Load);
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmQLSV_FormClosing); // ĐÃ THÊM
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvStudent)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		#endregion

		// ... (các khai báo controls khác)
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtStudentID;
		private System.Windows.Forms.TextBox txtFullName;
		private System.Windows.Forms.RadioButton optFemale;
		private System.Windows.Forms.RadioButton optMale;
		private System.Windows.Forms.TextBox txtAverageScore;
		private System.Windows.Forms.ComboBox cmbFaculty;
		private System.Windows.Forms.Button btnDelete;
		private System.Windows.Forms.Button btnUpdate;
		private System.Windows.Forms.DataGridView dgvStudent;
		private System.Windows.Forms.DataGridViewTextBoxColumn colStudentID;
		private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
		private System.Windows.Forms.DataGridViewTextBoxColumn colGender;
		private System.Windows.Forms.DataGridViewTextBoxColumn colAverageScore;
		private System.Windows.Forms.DataGridViewTextBoxColumn colFaculty;
		private System.Windows.Forms.Label lblTotalMale;
		private System.Windows.Forms.Label lblTotalFemale;
	}
}