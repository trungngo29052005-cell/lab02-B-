using System;
using System.Security.Principal;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Lab02_04
{
	public partial class frmBank : Form
	{
		public frmBank()
		{
			InitializeComponent();
		}

		private void frmBank_Load(object sender, EventArgs e)
		{
			// Cấu hình ListView
			lvAccounts.View = View.Details;
			lvAccounts.FullRowSelect = true;
			lvAccounts.GridLines = true;
			lvAccounts.Columns.Add("Số TK", 100);
			lvAccounts.Columns.Add("Tên KH", 150);
			lvAccounts.Columns.Add("Địa chỉ", 200);
			lvAccounts.Columns.Add("Số tiền", 100, HorizontalAlignment.Right);
			UpdateTotal();
		}

		private ListViewItem FindAccount(string accountNumber)
		{
			foreach (ListViewItem item in lvAccounts.Items)
			{
				if (item.SubItems[0].Text == accountNumber)
					return item;
			}
			return null;
		}

		private void UpdateTotal()
		{
			decimal total = 0;
			foreach (ListViewItem item in lvAccounts.Items)
			{
				if (decimal.TryParse(item.SubItems[3].Text, out decimal amount))
					total += amount;
			}
			lblTotal.Text = $"Tổng tiền: {total:N0}đ";
		}

		private void btnUpdate_Click(object sender, EventArgs e)
		{
			try
			{
				string acc = txtAccount.Text.Trim();
				string name = txtName.Text.Trim();
				string address = txtAddress.Text.Trim();
				string moneyStr = txtMoney.Text.Trim();

				// 4.1: Kiểm tra đủ thông tin
				if (string.IsNullOrWhiteSpace(acc) ||
					string.IsNullOrWhiteSpace(name) ||
					string.IsNullOrWhiteSpace(address) ||
					string.IsNullOrWhiteSpace(moneyStr))
				{
					MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (!decimal.TryParse(moneyStr, out decimal money) || money < 0)
				{
					MessageBox.Show("Số tiền không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				ListViewItem existing = FindAccount(acc);

				if (existing == null)
				{
					// Thêm mới
					ListViewItem newItem = new ListViewItem(new string[]
					{
						acc, name, address, money.ToString("N0")
					});
					lvAccounts.Items.Add(newItem);
					MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				else
				{
					// Cập nhật
					existing.SubItems[1].Text = name;
					existing.SubItems[2].Text = address;
					existing.SubItems[3].Text = money.ToString("N0");
					MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}

				UpdateTotal();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			string acc = txtAccount.Text.Trim();
			ListViewItem item = FindAccount(acc);

			if (item == null)
			{
				MessageBox.Show("Không tìm thấy số tài khoản cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			var result = MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result == DialogResult.Yes)
			{
				lvAccounts.Items.Remove(item);
				MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				UpdateTotal();
			}
		}

		private void lvAccounts_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (lvAccounts.SelectedItems.Count > 0)
			{
				ListViewItem item = lvAccounts.SelectedItems[0];
				txtAccount.Text = item.SubItems[0].Text;
				txtName.Text = item.SubItems[1].Text;
				txtAddress.Text = item.SubItems[2].Text;
				// Loại bỏ dấu phân cách nghìn khi hiển thị lại
				string moneyStr = item.SubItems[3].Text.Replace(".", "").Replace("đ", "").Trim();
				txtMoney.Text = moneyStr;
			}
		}
	}
}