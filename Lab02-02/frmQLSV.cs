using System;
using System.Windows.Forms;

namespace Lab02_02
{
    public partial class frmQLSV : Form
    {
        public frmQLSV()
        {
            InitializeComponent();
        }

        // --- HÀM THÊM 10 DỮ LIỆU MẪU ---
        private void SeedData()
        {
            dgvStudent.Rows.Add("2180001", "Nguyễn Văn An", "Nam", "8.5", "CNTT");
            dgvStudent.Rows.Add("2180002", "Lê Thị Lan", "Nữ", "7.2", "QTKD");
            dgvStudent.Rows.Add("2180003", "Trần Minh Tâm", "Nam", "9.0", "CNTT");
            dgvStudent.Rows.Add("2180004", "Phạm Thu Hương", "Nữ", "6.5", "NNA");
            dgvStudent.Rows.Add("2180005", "Đỗ Văn Hùng", "Nam", "5.8", "CNTT");
            dgvStudent.Rows.Add("2180006", "Vũ Thị Mai", "Nữ", "8.1", "QTKD");
            dgvStudent.Rows.Add("2180007", "Ngô Thanh Sơn", "Nam", "7.9", "NNA");
            dgvStudent.Rows.Add("2180008", "Hoàng Văn Nam", "Nam", "6.0", "CNTT");
            dgvStudent.Rows.Add("2180009", "Đặng Thị Hoa", "Nữ", "9.5", "QTKD");
            dgvStudent.Rows.Add("2180010", "Bùi Quang Huy", "Nam", "7.0", "NNA");
        }

        // --- SỰ KIỆN LOAD FORM ---
        private void frmQLSV_Load(object sender, EventArgs e)
        {
            cmbFaculty.SelectedIndex = 0; // Mặc định khoa QTKD
            optFemale.Checked = true;     // Mặc định Nữ

            // Cài đặt cho ô tìm kiếm
            cmbTimKhoa.SelectedIndex = 0; // Chọn "Tất cả"

            SeedData(); // Thêm 10 sinh viên
            CalculateTotalStudents();
        }

        // --- XỬ LÝ TÌM KIẾM NGAY TRÊN FORM ---
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string timMa = txtTimMa.Text.Trim().ToLower();
                string timTen = txtTimTen.Text.Trim().ToLower();
                string timKhoa = cmbTimKhoa.Text; // "Tất cả", "QTKD",...

                int countFound = 0;

                // Duyệt qua tất cả các dòng trong Grid
                foreach (DataGridViewRow row in dgvStudent.Rows)
                {
                    // Bỏ qua dòng mới chưa có dữ liệu
                    if (row.IsNewRow || row.Cells[0].Value == null) continue;

                    // Lấy dữ liệu của dòng hiện tại
                    string id = row.Cells[0].Value.ToString().ToLower();
                    string name = row.Cells[1].Value.ToString().ToLower();
                    string faculty = row.Cells[4].Value.ToString();

                    // Kiểm tra điều kiện (Logic AND)
                    bool matchID = string.IsNullOrEmpty(timMa) || id.Contains(timMa);
                    bool matchName = string.IsNullOrEmpty(timTen) || name.Contains(timTen);
                    bool matchFaculty = (timKhoa == "Tất cả") || (faculty == timKhoa);

                    // Nếu thỏa mãn thì hiện dòng đó, không thì ẩn đi
                    if (matchID && matchName && matchFaculty)
                    {
                        row.Visible = true;
                        countFound++;
                    }
                    else
                    {
                        row.Visible = false;
                    }
                }

                // Nếu xóa trắng hết điều kiện thì hiện lại tất cả
                if (string.IsNullOrEmpty(timMa) && string.IsNullOrEmpty(timTen) && timKhoa == "Tất cả")
                {
                    CalculateTotalStudents(); // Đếm lại toàn bộ
                }
                else
                {
                    // Cập nhật số lượng tìm thấy (tạm thời hiển thị lên Label tổng)
                    lblTotalStudents.Text = $"Kết quả tìm kiếm: {countFound} sinh viên";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        // --- CÁC HÀM XỬ LÝ THÊM/XÓA/SỬA (GIỮ NGUYÊN) ---
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtStudentID.Text) || string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtAverageScore.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!float.TryParse(txtAverageScore.Text, out float score) || score < 0 || score > 10)
                {
                    MessageBox.Show("Điểm trung bình phải từ 0 đến 10!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int rowIndex = GetSelectedRow(txtStudentID.Text.Trim());
                if (rowIndex == -1) // Thêm mới
                {
                    rowIndex = dgvStudent.Rows.Add();
                    InsertUpdate(rowIndex);
                    MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else // Cập nhật
                {
                    InsertUpdate(rowIndex);
                    // Nếu dòng đó đang bị ẩn do tìm kiếm thì hiện nó lên để người dùng thấy kết quả
                    dgvStudent.Rows[rowIndex].Visible = true;
                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CalculateTotalStudents();
                ClearInputControls();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string idToDelete = txtStudentID.Text.Trim();
                int rowIndex = GetSelectedRow(idToDelete);
                if (rowIndex == -1) { MessageBox.Show("Không tìm thấy MSSV cần xóa!", "Thông báo"); return; }

                if (MessageBox.Show($"Chắc chắn xóa sinh viên {idToDelete}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    dgvStudent.Rows.RemoveAt(rowIndex);
                    CalculateTotalStudents();
                    ClearInputControls();
                    MessageBox.Show("Xóa thành công!");
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        // Hàm hỗ trợ
        private int GetSelectedRow(string studentID)
        {
            for (int i = 0; i < dgvStudent.Rows.Count; i++)
            {
                // Chỉ tìm trong các dòng đang HIỆN (nếu muốn xóa cả dòng ẩn thì bỏ check Visible)
                if (dgvStudent.Rows[i].Cells[0].Value != null &&
                    dgvStudent.Rows[i].Cells[0].Value.ToString() == studentID)
                {
                    return i;
                }
            }
            return -1;
        }

        private void InsertUpdate(int selectedRow)
        {
            dgvStudent.Rows[selectedRow].Cells[0].Value = txtStudentID.Text.Trim();
            dgvStudent.Rows[selectedRow].Cells[1].Value = txtFullName.Text.Trim();
            dgvStudent.Rows[selectedRow].Cells[2].Value = optFemale.Checked ? "Nữ" : "Nam";
            dgvStudent.Rows[selectedRow].Cells[3].Value = float.Parse(txtAverageScore.Text).ToString("0.00");
            dgvStudent.Rows[selectedRow].Cells[4].Value = cmbFaculty.Text;
        }

        private void CalculateTotalStudents()
        {
            int countMale = 0, countFemale = 0;
            // Chỉ đếm các dòng đang hiển thị (Visible = true)
            foreach (DataGridViewRow row in dgvStudent.Rows)
            {
                if (row.Visible && row.Cells[2].Value != null)
                {
                    if (row.Cells[2].Value.ToString() == "Nam") countMale++;
                    else if (row.Cells[2].Value.ToString() == "Nữ") countFemale++;
                }
            }
            lblTotalStudents.Text = $"Tổng SV Nam: {countMale} - Nữ: {countFemale}";
        }

        private void ClearInputControls()
        {
            txtStudentID.Clear(); txtFullName.Clear(); txtAverageScore.Clear();
            optFemale.Checked = true; cmbFaculty.SelectedIndex = 0;
            txtStudentID.ReadOnly = false; txtStudentID.Focus();
        }

        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvStudent.Rows.Count)
            {
                var row = dgvStudent.Rows[e.RowIndex];
                if (row.Cells[0].Value != null)
                {
                    txtStudentID.Text = row.Cells[0].Value.ToString();
                    txtFullName.Text = row.Cells[1].Value.ToString();
                    if (row.Cells[2].Value.ToString() == "Nam") optMale.Checked = true; else optFemale.Checked = true;
                    txtAverageScore.Text = row.Cells[3].Value.ToString();
                    cmbFaculty.Text = row.Cells[4].Value.ToString();
                    txtStudentID.ReadOnly = true;
                }
            }
        }
    }
}