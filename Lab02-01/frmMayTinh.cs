using System;
using System.Windows.Forms;

namespace Lab02_01
{
    public partial class frmMayTinh : Form
    {
        public frmMayTinh()
        {
            InitializeComponent();
        }

        // --- Event Handler cho nút Cộng (+) ---
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Xử lý sự kiện cộng 2 số
                double num1 = double.Parse(txtNumber1.Text);
                double num2 = double.Parse(txtNumber2.Text);

                double result = num1 + num2;
                txtAnswer.Text = result.ToString();
            }
            catch (FormatException)
            {
                // Khi nhập liệu không phải là số
                MessageBox.Show("Lỗi: Vui lòng nhập hai số hợp lệ vào ô Number!", "Lỗi Nhập Liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAnswer.Text = string.Empty;
            }
            catch (Exception ex) // Khi gặp bất kỳ lỗi nào khác
            {
                MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAnswer.Text = "Lỗi";
            }
        }

        // --- Event Handler cho nút Trừ (-) ---
        private void btnSub_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = double.Parse(txtNumber1.Text);
                double num2 = double.Parse(txtNumber2.Text);

                double result = num1 - num2;
                txtAnswer.Text = result.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Lỗi: Vui lòng nhập hai số hợp lệ vào ô Number!", "Lỗi Nhập Liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAnswer.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAnswer.Text = "Lỗi";
            }
        }

        // --- Event Handler cho nút Nhân (x) ---
        private void btnMul_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = double.Parse(txtNumber1.Text);
                double num2 = double.Parse(txtNumber2.Text);

                double result = num1 * num2;
                txtAnswer.Text = result.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Lỗi: Vui lòng nhập hai số hợp lệ vào ô Number!", "Lỗi Nhập Liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAnswer.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAnswer.Text = "Lỗi";
            }
        }

        // --- Event Handler cho nút Chia (/) ---
        private void btnDiv_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = double.Parse(txtNumber1.Text);
                double num2 = double.Parse(txtNumber2.Text);

                // Xử lý lỗi chia cho 0 trước khi thực hiện phép chia
                if (num2 == 0)
                {
                    MessageBox.Show("Lỗi: Không thể chia cho 0!", "Lỗi Phép Toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAnswer.Text = "Lỗi (Chia 0)";
                    return; // Thoát khỏi hàm nếu gặp lỗi chia 0
                }

                double result = num1 / num2;
                txtAnswer.Text = result.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Lỗi: Vui lòng nhập hai số hợp lệ vào ô Number!", "Lỗi Nhập Liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAnswer.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAnswer.Text = "Lỗi";
            }
        }
    }
}