using Lab05.BUS;
using Lab05.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Lab05.GUI
{
    public partial class frmStudent : Form
    {

        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();

        public frmStudent()
        {
            InitializeComponent();
        }

        private void frmStudent_Load(object sender, EventArgs e)
        {
            try
            {
                setGridViewStyle();
                var listFacultys = facultyService.GetAll();
                var listStudents = studentService.GetAll();
                FillFalcultyCombobox(listFacultys);
                BindGrid(listStudents);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FillFalcultyCombobox(List<Faculty> listFacultys)
        {
            listFacultys.Insert(0, new Faculty());
            this.cmbKhoa.DataSource = listFacultys;
            this.cmbKhoa.DisplayMember = "FacultyName";
            this.cmbKhoa.ValueMember = "FacultyID";
        }

        private void BindGrid(List<Student> listStudent)
        {
            dataGridView1.Rows.Clear();
            foreach (var items in listStudent)
            {
                int index = dataGridView1.Rows.Add();
                dataGridView1.Rows[index].Cells[0].Value = items.StudentID;
                dataGridView1.Rows[index].Cells[1].Value = items.FullName;
                if (items.Faculty != null)
                {
                    dataGridView1.Rows[index].Cells[2].Value = items.Faculty.FacultyName;
                    dataGridView1.Rows[index].Cells[3].Value = items.AverageScore + "";
                }
                if (items.MajorID != null)
                {
                    dataGridView1.Rows[index].Cells[4].Value = items.Major.Name + "";
                }
                LoadAvatar(items.StudentID);
            }
        }

        public void setGridViewStyle()
        {

        }

        private string avatarFilePath = string.Empty;

        private void btnUpAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png) |*.jpg; *.jpeg; *.png";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    avatarFilePath = openFileDialog.FileName;
                    pictureBox1.Image = Image.FromFile(avatarFilePath);
                }
            }
        }

        private void LoadAvatar(string studentID)
        {
            const string ImagesFolderName = "Images";
            string folderPath = Path.Combine(Application.StartupPath, ImagesFolderName);

            var student = studentService.FindById(studentID);
            if (student == null || string.IsNullOrEmpty(student.Avatar))
            {
                pictureBox1.Image = null;
                return;
            }

            string avatarFilePath = Path.Combine(folderPath, student.Avatar);

            if (File.Exists(avatarFilePath))
            {
                try
                {
                    using (var avatarImage = Image.FromFile(avatarFilePath))
                    {
                        pictureBox1.Image = new Bitmap(avatarImage);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading avatar:{ex.Message}\nStack Trace: {ex.StackTrace}");
                    pictureBox1.Image = null;
                }
            }
            else
            {
                pictureBox1.Image = null;
            }
        }

        private string SaveAvatar(string sourceFilePath, string studentID)
        {
            const string ImagesFolderName = "Images";
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(sourceFilePath) || string.IsNullOrWhiteSpace(studentID))
                {
                    throw new ArgumentException("Source file path and student ID must not be null or empty.");
                }

                if (!File.Exists(sourceFilePath))
                {
                    throw new FileNotFoundException($"Source file not found: {sourceFilePath}");
                }

                // Create target folder if it doesn't exist
                string folderPath = Path.Combine(Application.StartupPath, ImagesFolderName);
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Construct target file path
                string fileExtension = Path.GetExtension(sourceFilePath);
                string targetFileName = $"{studentID}{fileExtension}";
                string targetFilePath = Path.Combine(folderPath, targetFileName);

                // Copy the file to the target path
                File.Copy(sourceFilePath, targetFilePath, overwrite: true);

                // Return the relative file name (e.g., "studentId.jpg")
                return targetFileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving avatar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var Student = studentService.FindById(txtMSV.Text) ?? new Student();
                Student.StudentID = txtMSV.Text.Trim();
                Student.FullName = txtHoTen.Text.Trim();
                Student.AverageScore = double.Parse(txtDiemTB.Text);
                Student.FacultyID = Convert.ToInt32(cmbKhoa.SelectedValue.ToString());

                if (!string.IsNullOrEmpty(avatarFilePath))
                {
                    string avatarFileName = SaveAvatar(avatarFilePath, txtMSV.Text);
                    if (!string.IsNullOrEmpty(avatarFileName))
                    {
                        Student.Avatar = avatarFileName;
                    }
                }

                studentService.InsertUpdate(Student);

                BindGrid(studentService.GetAll());

                avatarFilePath = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding data: {ex.Message}", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            var listStudents = new List<Student>();
            if (this.checkBox1.Checked)
            {
                listStudents = studentService.GetAllHasNoMajor();
            }
            else
            {
                listStudents = studentService.GetAll();
            }
            BindGrid(listStudents);
        }

        private void đăngKýToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRegister frmRegister = new frmRegister();
            frmRegister.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có chọn dòng nào không
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy ID sinh viên từ cột 1 (StudentID)
            int studentID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[1].Value);

            // Xác nhận xóa
            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sinh viên này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    // Gọi service để xóa
                    studentService.Delete(studentID.ToString());


                    // Load lại danh sách sinh viên
                    Faculty selectedFaculty = cmbKhoa.SelectedItem as Faculty;
                    if (selectedFaculty != null)
                    {
                        var listStudents = studentService.GetAllHasMajor(selectedFaculty.FacultyID);
                        BindGrid(listStudents);
                    }

                    MessageBox.Show("Đã xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa sinh viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}
