using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLSinhVien
{
    public partial class frm_QLSV : Form
    {
        public frm_QLSV()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btn_Them_Sua_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (string.IsNullOrWhiteSpace(txt_Mssv.Text) ||
                    string.IsNullOrWhiteSpace(txt_Hoten.Text) ||
                    string.IsNullOrWhiteSpace(txt_Dtb.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                if (!float.TryParse(txt_Dtb.Text, out float dtb))
                {
                    MessageBox.Show("Điểm trung bình phải là số!");
                    return;
                }

                
                string studentID = txt_Mssv.Text;

               
                int selectedRow = GetSelectedRow(studentID);

                if (selectedRow == -1) 
                {
               
                    selectedRow = dgv_Student.Rows.Add();

               
                    InsertUpdate(selectedRow);

                    MessageBox.Show("Thêm mới dữ liệu thành công!");
                }
                else 
                {
                
                    InsertUpdate(selectedRow);

                    MessageBox.Show("Cập nhật dữ liệu thành công!");
                }

               
                UpdateStudentCounts();

            
                txt_Mssv.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            try
            {
                string studentID = txt_Mssv.Text;

            
                int selectedRow = GetSelectedRow(studentID);

                if (selectedRow == -1)
                {
                    MessageBox.Show("Không tìm thấy MSSV cần xóa!");
                    return;
                }

                DialogResult dr = MessageBox.Show($"Bạn có muốn xóa sinh viên {studentID}?", 
                    "YES/NO", MessageBoxButtons.YesNo);

                if (dr == DialogResult.Yes)
                {
                    dgv_Student.Rows.RemoveAt(selectedRow);
                    MessageBox.Show("Xóa sinh viên thành công!");
                    UpdateStudentCounts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }
        }

        private void cb_Nganh_SelectedIndexChanged(object sender, EventArgs e)
        {
    
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
            
                if (e.RowIndex != -1 && dgv_Student.Rows[e.RowIndex].Cells[0].Value != null)
                {
              
                    int selectedRow = e.RowIndex;

                    txt_Mssv.Text = dgv_Student.Rows[selectedRow].Cells[0].Value.ToString();
                    txt_Hoten.Text = dgv_Student.Rows[selectedRow].Cells[1].Value.ToString();

                    string gioitinh = dgv_Student.Rows[selectedRow].Cells[2].Value.ToString();
                    if (gioitinh == "Nữ") rb_Nu.Checked = true;
                    else rb_Nam.Checked = true;

                    txt_Dtb.Text = dgv_Student.Rows[selectedRow].Cells[3].Value.ToString();
                    cb_Nganh.Text = dgv_Student.Rows[selectedRow].Cells[4].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi khi chọn dòng: " + ex.Message);
            }
        }

        private void frm_QLSV_Load(object sender, EventArgs e)
        {
            try
            {
         
                cb_Nganh.SelectedIndex = 0;

           
                rb_Nu.Checked = true;

             
                txt_tongNam.Text = "0";
                txt_tongNu.Text = "0";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            dgv_Student.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_Student.ColumnHeadersHeight = 30;
        }

        private void txt_Mssv_TextChanged(object sender, EventArgs e)
        {

        }

 
        private int GetSelectedRow(string studentID)
        {
            for (int i = 0; i < dgv_Student.Rows.Count; i++)
            {
   
                if (dgv_Student.Rows[i].Cells[0].Value != null)
                {
                    if (dgv_Student.Rows[i].Cells[0].Value.ToString() == studentID)
                    {
                        return i;
                    }
                }
            }
            return -1;
        }

      
        private void InsertUpdate(int selectedRow)
        {
            dgv_Student.Rows[selectedRow].Cells[0].Value = txt_Mssv.Text;
            dgv_Student.Rows[selectedRow].Cells[1].Value = txt_Hoten.Text;
            dgv_Student.Rows[selectedRow].Cells[2].Value = rb_Nu.Checked ? "Nữ" : "Nam"; 
            dgv_Student.Rows[selectedRow].Cells[3].Value = float.Parse(txt_Dtb.Text).ToString();
            dgv_Student.Rows[selectedRow].Cells[4].Value = cb_Nganh.Text;
        }

        
        private void UpdateStudentCounts()
        {
            int namCount = 0;
            int nuCount = 0;

            for (int i = 0; i < dgv_Student.Rows.Count; i++)
            {
                if (dgv_Student.Rows[i].Cells[0].Value != null)
                {
                    string gioitinh = dgv_Student.Rows[i].Cells[2].Value.ToString();
                    if (gioitinh == "Nam") namCount++;
                    else if (gioitinh == "Nữ") nuCount++;
                }
            }
            txt_tongNam.Text = namCount.ToString();
            txt_tongNu.Text = nuCount.ToString();
        }

    }
}
