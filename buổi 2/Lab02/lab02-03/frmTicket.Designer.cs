namespace Lab02_03
{
	partial class frmTicket
	{
		private System.ComponentModel.IContainer components = null;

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
			this.grpSeats = new System.Windows.Forms.GroupBox();
			this.lblTotal = new System.Windows.Forms.Label();
			this.btnChoose = new System.Windows.Forms.Button();
			this.btnCancel = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// grpSeats
			// 
			this.grpSeats.Location = new System.Drawing.Point(12, 12);
			this.grpSeats.Name = "grpSeats";
			this.grpSeats.Size = new System.Drawing.Size(320, 280);
			this.grpSeats.TabIndex = 0;
			this.grpSeats.TabStop = false;
			this.grpSeats.Text = "Sơ đồ ghế ngồi";
			// 
			// lblTotal
			// 
			this.lblTotal.AutoSize = true;
			this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTotal.Location = new System.Drawing.Point(350, 50);
			this.lblTotal.Name = "lblTotal";
			this.lblTotal.Size = new System.Drawing.Size(132, 20);
			this.lblTotal.TabIndex = 1;
			this.lblTotal.Text = "Tổng tiền: 0đ";
			// 
			// btnChoose
			// 
			this.btnChoose.Location = new System.Drawing.Point(360, 100);
			this.btnChoose.Name = "btnChoose";
			this.btnChoose.Size = new System.Drawing.Size(100, 40);
			this.btnChoose.TabIndex = 2;
			this.btnChoose.Text = "CHỌN";
			this.btnChoose.UseVisualStyleBackColor = true;
			this.btnChoose.Click += new System.EventHandler(this.btnChoose_Click);
			// 
			// btnCancel
			// 
			this.btnCancel.Location = new System.Drawing.Point(360, 160);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(100, 40);
			this.btnCancel.TabIndex = 3;
			this.btnCancel.Text = "HỦY BỎ";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
			// 
			// frmTicket
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(480, 310);
			this.Controls.Add(this.btnCancel);
			this.Controls.Add(this.btnChoose);
			this.Controls.Add(this.lblTotal);
			this.Controls.Add(this.grpSeats);
			this.Name = "frmTicket";
			this.Text = "Bán vé rạp chiếu phim";
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		#endregion

		private System.Windows.Forms.GroupBox grpSeats;
		private System.Windows.Forms.Label lblTotal;
		private System.Windows.Forms.Button btnChoose;
		private System.Windows.Forms.Button btnCancel;
	}
}