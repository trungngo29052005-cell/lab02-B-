using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;
using System.Security.Cryptography;

namespace Lab02_02
{
	public partial class frmQLSV : Form
	{
		public frmQLSV()
		{
			InitializeComponent();
		}

		private void frmQLSV_Load(object sender, EventArgs e)
		{
			cmbFaculty.SelectedIndex = 0;
			optFemale.Checked = true;
			cmbFilterFaculty.SelectedIndex = 0; // Mặc định Lọc là "Tất cả"

			// DỮ LIỆU MẪU: Đảm bảo thêm 6 giá trị (Thêm "" cho cột Rank)
			var sampleStudents = new[]
			{
				new object[] { "2101000001", "Nguyễn Văn A", "Nam", 7.5f, "CNTT" },
				new object[] { "2101000002", "Trần Thị B", "Nữ", 8.2f, "CNTT" },
				new object[] { "2101000003", "Lê Văn C", "Nam", 6.8f, "QTKD" },
				new object[] { "2101000004", "Phạm Thị D", "Nữ", 9.0f, "NNA" },
				new object[] { "2101000005", "Hoàng Văn E", "Nam", 5.5f, "CNTT" },
				new object[] { "2101000006", "Vũ Thị F", "Nữ", 7.9f, "QTKD" },
				new object[] { "2101000007", "Đặng Văn G", "Nam", 8.7f, "CNTT" },
				new object[] { "2101000008", "Bùi Thị H", "Nữ", 6.3f, "NNA" },
				new object[] { "2101000009", "Ngô Văn I", "Nam", 9.5f, "CNTT" },
				new object[] { "2101000010", "Đỗ Thị K", "Nữ", 7.1f, "QTKD" }
			};

			foreach (var student in sampleStudents)
			{
				// Thêm cột Rank rỗng ("")
				var rowData = student.Concat(new object[] { "" }).ToArray();
				dgvStudent.Rows.Add(rowData);
			}

			// Cập nhật tất cả dữ liệu sau khi nạp mẫu
			UpdateTotalCount();
			CalculateAndDisplayRank();
			SortStudentsByRank(); // GỌI MỚI: Sắp xếp ngay sau khi load
		}

		// CẬP NHẬT: Tính toán và cập nhật chính xác số lượng Nam/Nữ ĐANG HIỂN THỊ
		private void UpdateTotalCount()
		{
			int male = 0, female = 0;
			foreach (DataGridViewRow row in dgvStudent.Rows)
			{
				if (row.IsNewRow) continue;

				// CHỈ TÍNH TOÁN NẾU DÒNG ĐANG HIỂN THỊ (KHÔNG BỊ LỌC ẨN)
				if (row.Visible == true && row.Cells["colGender"].Value != null)
				{
					string gender = row.Cells["colGender"].Value.ToString();
					if (gender == "Nam") male++;
					else if (gender == "Nữ") female++;
				}
			}
			lblTotalMale.Text = $"Tổng Nam: {male}";
			lblTotalFemale.Text = $"Tổng Nữ: {female}";
		}

		// ----------------------------------------------------------------------
		// CHỨC NĂNG XẾP HẠNG
		// ----------------------------------------------------------------------

		// HÀM 1: Tính toán và gán thứ hạng vào cột 'colRank'
		private void CalculateAndDisplayRank()
		{
			// 1. Thu thập dữ liệu: List các MSSV, Điểm TB, và Index của dòng
			var studentScores = new List<(string studentID, float score, int rowIndex)>();

			foreach (DataGridViewRow row in dgvStudent.Rows)
			{
				if (row.IsNewRow || row.Cells["colStudentID"].Value == null) continue;

				// Lấy Điểm TB
				if (float.TryParse(row.Cells["colAverageScore"].Value?.ToString(), out float score))
				{
					studentScores.Add((
						row.Cells["colStudentID"].Value.ToString(),
						score,
						row.Index
					));
				}
				else
				{
					// Đặt thứ hạng là "?" nếu điểm không hợp lệ
					row.Cells["colRank"].Value = "?";
				}
			}

			if (studentScores.Count == 0) return;

			// 2. Sắp xếp: Sắp xếp danh sách theo Điểm TB giảm dần
			var rankedStudents = studentScores.OrderByDescending(s => s.score).ToList();

			// 3. Gán thứ hạng
			int currentRank = 1;
			float previousScore = float.MaxValue;

			for (int i = 0; i < rankedStudents.Count; i++)
			{
				var student = rankedStudents[i];

				// Xử lý trường hợp đồng hạng (cùng điểm trung bình)
				if (student.score < previousScore)
				{
					currentRank = i + 1;
				}

				// Gán thứ hạng vào cột colRank trong DataGridView
				dgvStudent.Rows[student.rowIndex].Cells["colRank"].Value = currentRank.ToString();

				previousScore = student.score;
			}
		}

		// HÀM 2: Sắp xếp các dòng trong DataGridView theo cột 'colRank'
		private void SortStudentsByRank()
		{
			// 1. Thu thập các dòng (rows) và thứ hạng (rank) dưới dạng số
			var rankedRows = new List<(DataGridViewRow row, int rank, object[] values)>();

			for (int i = 0; i < dgvStudent.Rows.Count; i++)
			{
				DataGridViewRow row = dgvStudent.Rows[i];

				// Bỏ qua dòng mới hoặc dòng không có thứ hạng hợp lệ
				if (row.IsNewRow || row.Cells["colRank"].Value == null) continue;

				if (int.TryParse(row.Cells["colRank"].Value.ToString(), out int rank))
				{
					// Lấy tất cả giá trị cells để phục vụ cho việc re-add
					object[] cellValues = new object[row.Cells.Count];
					for (int j = 0; j < row.Cells.Count; j++)
					{
						cellValues[j] = row.Cells[j].Value;
					}

					rankedRows.Add((row, rank, cellValues));
				}
			}

			if (rankedRows.Count == 0) return;

			// 2. Sắp xếp danh sách dòng theo thứ hạng tăng dần
			var sortedRows = rankedRows.OrderBy(item => item.rank).ToList();

			// 3. Xóa tất cả các dòng khỏi DataGridView
			dgvStudent.Rows.Clear();

			// 4. Thêm các dòng đã sắp xếp trở lại DataGridView
			foreach (var item in sortedRows)
			{
				dgvStudent.Rows.Add(item.values);
			}

			// QUAN TRỌNG: Gọi lại bộ lọc sau khi sắp xếp để khôi phục trạng thái hiển thị 
			// và cập nhật lại tổng số (vì dgvStudent.Rows.Clear() đã xóa trạng thái Visible)
			cmbFilterFaculty_SelectedIndexChanged(null, null);
		}

		// ----------------------------------------------------------------------
		// CÁC HÀM XỬ LÝ SỰ KIỆN CỦA FORM
		// ----------------------------------------------------------------------

		private int GetRowIndexByID(string studentID)
		{
			for (int i = 0; i < dgvStudent.Rows.Count; i++)
			{
				var cell = dgvStudent.Rows[i].Cells["colStudentID"].Value;
				if (cell != null && cell.ToString() == studentID)
					return i;
			}
			return -1;
		}

		private void btnUpdate_Click(object sender, EventArgs e)
		{
			try
			{
				string id = txtStudentID.Text.Trim();
				string name = txtFullName.Text.Trim();
				string score = txtAverageScore.Text.Trim();
				string faculty = cmbFaculty.Text;

				if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(score))
				{
					MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (!float.TryParse(score, out _))
				{
					MessageBox.Show("Điểm trung bình không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				string gender = optMale.Checked ? "Nam" : "Nữ";
				int rowIndex = GetRowIndexByID(id);

				if (rowIndex == -1)
				{
					// Thêm mới (Thêm cột Rank rỗng)
					dgvStudent.Rows.Add(id, name, gender, score, faculty, "");
					MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				else
				{
					// Cập nhật (Giữ cột Rank hiện tại)
					string currentRank = dgvStudent.Rows[rowIndex].Cells["colRank"].Value?.ToString() ?? "";
					dgvStudent.Rows[rowIndex].SetValues(id, name, gender, score, faculty, currentRank);
					MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}

				// GỌI CÁC HÀM CẬP NHẬT TOÀN BỘ DỮ LIỆU
				CalculateAndDisplayRank();
				SortStudentsByRank(); // GỌI MỚI: Sắp xếp theo hạng sau khi thêm/sửa
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			string id = txtStudentID.Text.Trim();
			int rowIndex = GetRowIndexByID(id);

			if (rowIndex == -1)
			{
				MessageBox.Show("Không tìm thấy MSSV cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (confirm == DialogResult.Yes)
			{
				dgvStudent.Rows.RemoveAt(rowIndex);
				MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

				// GỌI CÁC HÀM CẬP NHẬT TOÀN BỘ DỮ LIỆU
				CalculateAndDisplayRank();
				SortStudentsByRank(); // GỌI MỚI: Sắp xếp theo hạng sau khi xóa
			}
		}

		// SỰ KIỆN CELL CLICK
		private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0 && e.RowIndex < dgvStudent.Rows.Count - 1)
			{
				var row = dgvStudent.Rows[e.RowIndex];
				txtStudentID.Text = row.Cells["colStudentID"].Value?.ToString() ?? "";
				txtFullName.Text = row.Cells["colFullName"].Value?.ToString() ?? "";
				txtAverageScore.Text = row.Cells["colAverageScore"].Value?.ToString() ?? "";

				string gender = row.Cells["colGender"].Value?.ToString() ?? "";
				optMale.Checked = (gender == "Nam");
				optFemale.Checked = (gender == "Nữ");

				string faculty = row.Cells["colFaculty"].Value?.ToString() ?? "";
				cmbFaculty.SelectedItem = faculty;
			}
		}

		// SỰ KIỆN LỌC
		private void cmbFilterFaculty_SelectedIndexChanged(object sender, EventArgs e)
		{
			string selectedFaculty = cmbFilterFaculty.Text;

			foreach (DataGridViewRow row in dgvStudent.Rows)
			{
				if (row.IsNewRow) continue;

				if (row.Cells["colFaculty"].Value != null)
				{
					string facultyOfStudent = row.Cells["colFaculty"].Value.ToString();

					if (selectedFaculty == "-- Tất cả --" || facultyOfStudent == selectedFaculty)
					{
						row.Visible = true;
					}
					else
					{
						row.Visible = false;
					}
				}
			}
			// Cập nhật lại tổng số sau khi lọc
			UpdateTotalCount();
		}

		// SỰ KIỆN XÁC NHẬN THOÁT
		private void frmQLSV_FormClosing(object sender, FormClosingEventArgs e)
		{
			DialogResult confirm = MessageBox.Show(
				"Bạn có chắc chắn muốn thoát chương trình?",
				"Xác nhận thoát",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Question
			);

			if (confirm == DialogResult.No)
			{
				e.Cancel = true;
			}
		}
	}
}