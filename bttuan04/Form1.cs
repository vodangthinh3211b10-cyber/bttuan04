using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bttuan04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void UpdateGenderCount()
        {
            int male = 0, female = 0;

            foreach (DataGridViewRow row in dgvStudent.Rows)
            {
                if (row.Cells[2].Value == null) continue;

                if (row.Cells[2].Value.ToString() == "Nam")
                    male++;
                else
                    female++;
            }

            lblMale.Text = "Nam: " + male;
            lblFemale.Text = "Nữ: " + female;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbFaculty.SelectedIndex = 0; // QTKD
            optFemale.Checked = true;

            lblMale.Text = "Nam: 0";
            lblFemale.Text = "Nữ: 0";
        }
        private int GetSelectedRow(string studentID)
        {
            for (int i = 0; i < dgvStudent.Rows.Count; i++)
            {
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
            dgvStudent.Rows[selectedRow].Cells[0].Value = txtStudentID.Text;
            dgvStudent.Rows[selectedRow].Cells[1].Value = txtFullName.Text;
            dgvStudent.Rows[selectedRow].Cells[2].Value = optFemale.Checked ? "Nữ" : "Nam";
            dgvStudent.Rows[selectedRow].Cells[3].Value = float.Parse(txtAverageScore.Text);
            dgvStudent.Rows[selectedRow].Cells[4].Value = cmbFaculty.Text;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtStudentID.Text == "" || txtFullName.Text == "" || txtAverageScore.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                int row = GetSelectedRow(txtStudentID.Text);

                if (row == -1)
                {
                    dgvStudent.Rows.Add();
                    InsertUpdate(dgvStudent.Rows.Count - 1);
                    MessageBox.Show("Thêm mới dữ liệu thành công!");
                }
                else
                {
                    InsertUpdate(row);
                    MessageBox.Show("Cập nhật dữ liệu thành công!");
                }

                UpdateGenderCount();
            }
            catch
            {
                MessageBox.Show("Dữ liệu không hợp lệ!");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int row = GetSelectedRow(txtStudentID.Text);

                if (row == -1)
                {
                    MessageBox.Show("Không tìm thấy MSSV cần xóa!");
                    return;
                }

                DialogResult dr = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo);

                if (dr == DialogResult.Yes)
                {
                    dgvStudent.Rows.RemoveAt(row);
                    MessageBox.Show("Xóa sinh viên thành công!");
                    UpdateGenderCount();
                }
            }
            catch
            {
                MessageBox.Show("Lỗi khi xóa!");
            }
        }

        private void dgvStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvStudent.Rows[e.RowIndex];

            txtStudentID.Text = row.Cells[0].Value.ToString();
            txtFullName.Text = row.Cells[1].Value.ToString();

            if (row.Cells[2].Value.ToString() == "Nam")
                optMale.Checked = true;
            else
                optFemale.Checked = true;

            txtAverageScore.Text = row.Cells[3].Value.ToString();
            cmbFaculty.Text = row.Cells[4].Value.ToString();
        }

    }
}
