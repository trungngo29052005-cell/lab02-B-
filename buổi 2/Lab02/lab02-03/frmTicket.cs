using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab02_03
{
	public partial class frmTicket : Form
	{
		private Button[] seats;
		private int[] prices = {
			30000, 30000, 30000, 30000, 30000,      // Ghế 1-5
            40000, 40000, 40000, 40000, 40000,      // Ghế 6-10
            50000, 50000, 50000, 50000, 50000,      // Ghế 11-15
            80000, 80000, 80000, 80000, 80000       // Ghế 16-20
        };

		public frmTicket()
		{
			InitializeComponent();
			InitializeSeats();
		}

		private void InitializeSeats()
		{
			seats = new Button[20];
			int top = 30;
			int left = 20;

			for (int i = 0; i < 20; i++)
			{
				Button btn = new Button
				{
					Name = "btnSeat" + (i + 1),
					Text = (i + 1).ToString(),
					Width = 50,
					Height = 40,
					Location = new Point(left, top),
					BackColor = Color.White,
					Tag = i // Lưu index ghế
				};
				btn.Click += Seat_Click;

				seats[i] = btn;
				grpSeats.Controls.Add(btn);

				left += 60;
				if ((i + 1) % 5 == 0) // Xuống dòng sau mỗi 5 ghế
				{
					left = 20;
					top += 50;
				}
			}
		}

		private void Seat_Click(object sender, EventArgs e)
		{
			Button btn = sender as Button;
			if (btn.BackColor == Color.Yellow)
			{
				MessageBox.Show("Ghế này đã được bán rồi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
			else if (btn.BackColor == Color.White)
			{
				btn.BackColor = Color.LightBlue;
			}
			else if (btn.BackColor == Color.LightBlue)
			{
				btn.BackColor = Color.White;
			}
		}

		private void btnChoose_Click(object sender, EventArgs e)
		{
			int total = 0;
			for (int i = 0; i < 20; i++)
			{
				if (seats[i].BackColor == Color.LightBlue)
				{
					seats[i].BackColor = Color.Yellow; // Đã bán
					total += prices[i];
				}
			}
			lblTotal.Text = "Tổng tiền: " + total.ToString("N0") + "đ";
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			for (int i = 0; i < 20; i++)
			{
				if (seats[i].BackColor == Color.LightBlue)
				{
					seats[i].BackColor = Color.White;
				}
			}
			lblTotal.Text = "Tổng tiền: 0đ";
		}
	}
}