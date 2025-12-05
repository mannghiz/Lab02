using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing; // Thư viện để dùng Color, Point, Size
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab02_03
{
    public partial class frmTicket : Form
    {
        public frmTicket()
        {
            InitializeComponent();
        }

        // 1. SỰ KIỆN LOAD FORM
        // Khi form chạy lên sẽ tự động vẽ 20 cái ghế
        private void frmTicket_Load(object sender, EventArgs e)
        {
            KhoiTaoGhe(5, 4); // 5 cột, 4 dòng
        }

        // Hàm hỗ trợ tạo ghế (Không cần kéo thả thủ công)
        private void KhoiTaoGhe(int cot, int dong)
        {
            int x, y, count = 1;
            int btnWidth = 50, btnHeight = 40, gap = 10;
            int startX = 20, startY = 20;

            // Xóa các control cũ nếu có để tránh trùng lặp
            grpGhe.Controls.Clear();

            for (int i = 0; i < dong; i++)
            {
                for (int j = 0; j < cot; j++)
                {
                    Button btn = new Button();
                    // Tính toạ độ
                    x = startX + j * (btnWidth + gap);
                    y = startY + i * (btnHeight + gap);

                    btn.Location = new Point(x, y);
                    btn.Size = new Size(btnWidth, btnHeight);
                    btn.Text = count.ToString();
                    btn.Name = "btnGhe" + count.ToString();
                    btn.BackColor = Color.White;
                    btn.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);

                    // Quan trọng: Gán sự kiện Click cho ghế
                    btn.Click += new EventHandler(btnSeat_Click);

                    grpGhe.Controls.Add(btn);
                    count++;
                }
            }
        }

        // 2. SỰ KIỆN CLICK VÀO TỪNG GHẾ (Logic đổi màu)
        private void btnSeat_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            if (btn.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế số " + btn.Text + " đã bán rồi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (btn.BackColor == Color.White)
            {
                btn.BackColor = Color.Blue; // Chọn
            }
            else if (btn.BackColor == Color.Blue)
            {
                btn.BackColor = Color.White; // Bỏ chọn
            }
        }

        // 3. NÚT CHỌN (Tính tiền và chốt vé)
        private void btnChon_Click(object sender, EventArgs e)
        {
            int tongTien = 0;
            bool coGheChon = false;

            foreach (Control c in grpGhe.Controls)
            {
                if (c is Button btn)
                {
                    if (btn.BackColor == Color.Blue)
                    {
                        btn.BackColor = Color.Yellow; // Chuyển sang màu đã bán
                        tongTien += TinhTien(int.Parse(btn.Text));
                        coGheChon = true;
                    }
                }
            }

            if (coGheChon)
            {
                // Cộng dồn hoặc hiển thị mới (tuỳ đề bài), ở đây mình hiển thị tổng vé vừa mua
                lblThanhTien.Text = tongTien.ToString("N0") + " VNĐ";
                MessageBox.Show("Thanh toán thành công: " + lblThanhTien.Text, "Thông báo");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn ghế trước khi thanh toán!", "Thông báo");
            }
        }

        // Hàm tính tiền theo hàng ghế
        private int TinhTien(int soGhe)
        {
            if (soGhe <= 5) return 30000;       // Hàng 1
            if (soGhe <= 10) return 40000;      // Hàng 2
            if (soGhe <= 15) return 50000;      // Hàng 3
            return 80000;                       // Hàng 4
        }

        // 4. NÚT HỦY (Reset ghế đang chọn về trắng)
        private void btnHuy_Click(object sender, EventArgs e)
        {
            foreach (Control c in grpGhe.Controls)
            {
                if (c is Button btn && btn.BackColor == Color.Blue)
                {
                    btn.BackColor = Color.White;
                }
            }
            lblThanhTien.Text = "0";
        }

        // 5. NÚT KẾT THÚC
        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}