using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab02_01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
			try
			{
				float number1 = float.Parse(txtNumber1.Text);
				float number2 = float.Parse(txtNumber2.Text);
				float result = number1 + number2;
				txtAnswer.Text = result.ToString();
			}
			catch (Exception ex) //Khi gặp bất kỳ lỗi nào sẽ vào catch
			{
				MessageBox.Show(ex.Message);
			}
		}

        private void btnSub_Click(object sender, EventArgs e)
        {
			try
			{
				// Xử lý sự kiện trừ 2 số
				float number1 = float.Parse(txtNumber1.Text);
				float number2 = float.Parse(txtNumber2.Text);

				float result = number1 - number2;

				txtAnswer.Text = result.ToString();
			}
			catch (Exception ex)
			{
				// Khi gặp bất kỳ lỗi nào (ví dụ: lỗi định dạng số) sẽ vào catch
				MessageBox.Show(ex.Message);
			}
		}

        private void btnMul_Click(object sender, EventArgs e)
        {
			try
			{
				// Xử lý sự kiện nhân 2 số
				float number1 = float.Parse(txtNumber1.Text);
				float number2 = float.Parse(txtNumber2.Text);

				float result = number1 * number2;

				txtAnswer.Text = result.ToString();
			}
			catch (Exception ex)
			{
				// Khi gặp bất kỳ lỗi nào sẽ vào catch
				MessageBox.Show(ex.Message);
			}
		}

        private void btnDiv_Click(object sender, EventArgs e)
        {
			try
			{
				// Xử lý sự kiện chia 2 số
				float number1 = float.Parse(txtNumber1.Text);
				float number2 = float.Parse(txtNumber2.Text);

				// Kiểm tra chia cho 0
				if (number2 == 0)
				{
					MessageBox.Show("Lỗi: Không thể chia cho số 0.");
					txtAnswer.Text = ""; // Xóa kết quả cũ
					return; // Thoát khỏi hàm
				}

				float result = number1 / number2;

				txtAnswer.Text = result.ToString();
			}
			catch (Exception ex)
			{
				// Khi gặp bất kỳ lỗi nào (ví dụ: lỗi định dạng số) sẽ vào catch
				MessageBox.Show(ex.Message);
			}
		}
    }
}
