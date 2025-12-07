using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DangThanhHoa_W2_02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        

        // ============================
        // FORM LOAD
        // ============================
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbcn.SelectedIndex = 0;  // Khoa mặc định
            rdnu.Checked = true;      // Mặc định Nữ
            txttongnam.Text = "0";
            txttongnu.Text = "0";

            dgvsinhvien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        // ============================
        // HÀM TÌM DÒNG THEO MSSV
        // ============================
        private int GetSelectedRow(string masv)
        {
            for (int i = 0; i < dgvsinhvien.Rows.Count; i++)
            {
                if (dgvsinhvien.Rows[i].Cells[0].Value != null &&
                    dgvsinhvien.Rows[i].Cells[0].Value.ToString() == masv)
                {
                    return i;
                }
            }
            return -1;
        }

        // ============================
        // HÀM THÊM / CẬP NHẬT
        // ============================
        private void InsertUpdate(int row)
        {
            dgvsinhvien.Rows[row].Cells[0].Value = txtmasv.Text;
            dgvsinhvien.Rows[row].Cells[1].Value = txthoten.Text;
            dgvsinhvien.Rows[row].Cells[2].Value = rdnam.Checked ? "Nam" : "Nữ";
            dgvsinhvien.Rows[row].Cells[3].Value = txtdtb.Text;
            dgvsinhvien.Rows[row].Cells[4].Value = cmbcn.Text;
        }


        private void btnthem_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtmasv.Text == "" || txthoten.Text == "" || txtdtb.Text == "")
                    throw new Exception("Vui lòng nhập đầy đủ thông tin!");

                int row = GetSelectedRow(txtmasv.Text);

                if (row == -1)  // Thêm mới
                {
                    row = dgvsinhvien.Rows.Add();
                    InsertUpdate(row);
                    MessageBox.Show("Thêm mới dữ liệu thành công!");
                }
                else            // Cập nhật
                {
                    InsertUpdate(row);
                    MessageBox.Show("Cập nhật dữ liệu thành công!");
                }

                CountGender();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi!");
            }
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            try
            {
                int row = GetSelectedRow(txtmasv.Text);

                if (row == -1)
                    throw new Exception("Không tìm thấy MSSV cần xóa!");

                DialogResult dr = MessageBox.Show(
                    "Bạn có chắc muốn xóa sinh viên này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (dr == DialogResult.Yes)
                {
                    dgvsinhvien.Rows.RemoveAt(row);
                    MessageBox.Show("Xóa sinh viên thành công!");
                    CountGender();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi!");
            }
        }

        private void dgvsinhvien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvsinhvien.Rows[e.RowIndex];

                txtmasv.Text = row.Cells[0].Value.ToString();
                txthoten.Text = row.Cells[1].Value.ToString();

                string gt = row.Cells[2].Value.ToString();
                if (gt == "Nam") rdnam.Checked = true;
                else rdnu.Checked = true;

                txtdtb.Text = row.Cells[3].Value.ToString();
                cmbcn.Text = row.Cells[4].Value.ToString();
            }
        }

        private void CountGender()
        {
            int nam = 0, nu = 0;

            foreach (DataGridViewRow row in dgvsinhvien.Rows)
            {
                if (row.Cells[2].Value != null)
                {
                    string gt = row.Cells[2].Value.ToString();
                    if (gt == "Nam") nam++;
                    else nu++;
                }
            }

            txttongnam.Text = nam.ToString();
            txttongnu.Text = nu.ToString();
        }

    }
}
