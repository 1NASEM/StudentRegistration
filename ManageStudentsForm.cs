using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace StudentRegistration;

public class ManageStudentsForm : Form
{
    private Label lblTitle;
    private Label lblFullName;
    private TextBox txtFullName;
    private Label lblGender;
    private RadioButton rbMale;
    private RadioButton rbFemale;
    private Label lblMajor;
    private ComboBox cmbMajor;
    private Label lblGPA;
    private TextBox txtGPA;
    private Label lblEnrollmentDate;
    private DateTimePicker dtpEnrollmentDate;
    
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    
    private DataGridView dgvStudents;
    
    private int selectedStudentId = 0;

    public ManageStudentsForm()
    {
        InitializeComponent();
        LoadData();
    }

    private void InitializeComponent()
    {
        this.Text = "Manage Students";
        this.Size = new Size(800, 600);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.WhiteSmoke;

        lblTitle = new Label();
        lblTitle.Text = "Student Registration Details";
        lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        lblTitle.Location = new Point(20, 20);
        lblTitle.AutoSize = true;
        this.Controls.Add(lblTitle);

        lblFullName = new Label() { Text = "Full Name:", Location = new Point(20, 70), AutoSize = true };
        txtFullName = new TextBox() { Location = new Point(150, 67), Width = 200 };
        this.Controls.Add(lblFullName);
        this.Controls.Add(txtFullName);

        lblGender = new Label() { Text = "Gender:", Location = new Point(20, 110), AutoSize = true };
        rbMale = new RadioButton() { Text = "Male", Location = new Point(150, 107), AutoSize = true, Checked = true };
        rbFemale = new RadioButton() { Text = "Female", Location = new Point(220, 107), AutoSize = true };
        this.Controls.Add(lblGender);
        this.Controls.Add(rbMale);
        this.Controls.Add(rbFemale);

        lblMajor = new Label() { Text = "Major:", Location = new Point(20, 150), AutoSize = true };
        cmbMajor = new ComboBox() { Location = new Point(150, 147), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbMajor.Items.AddRange(new string[] { "Computer Science", "Engineering", "Business", "Arts", "Science" });
        cmbMajor.SelectedIndex = 0;
        this.Controls.Add(lblMajor);
        this.Controls.Add(cmbMajor);

        lblGPA = new Label() { Text = "GPA:", Location = new Point(400, 70), AutoSize = true };
        txtGPA = new TextBox() { Location = new Point(520, 67), Width = 150 };
        this.Controls.Add(lblGPA);
        this.Controls.Add(txtGPA);

        lblEnrollmentDate = new Label() { Text = "Enrollment Date:", Location = new Point(400, 110), AutoSize = true };
        dtpEnrollmentDate = new DateTimePicker() { Location = new Point(520, 107), Width = 150, Format = DateTimePickerFormat.Short };
        this.Controls.Add(lblEnrollmentDate);
        this.Controls.Add(dtpEnrollmentDate);

        btnAdd = new Button() { Text = "Add", Location = new Point(150, 200), Width = 90, BackColor = Color.LightGreen };
        btnAdd.Click += BtnAdd_Click;
        this.Controls.Add(btnAdd);

        btnUpdate = new Button() { Text = "Update", Location = new Point(260, 200), Width = 90, BackColor = Color.LightBlue };
        btnUpdate.Click += BtnUpdate_Click;
        this.Controls.Add(btnUpdate);

        btnDelete = new Button() { Text = "Delete", Location = new Point(370, 200), Width = 90, BackColor = Color.LightCoral };
        btnDelete.Click += BtnDelete_Click;
        this.Controls.Add(btnDelete);

        btnClear = new Button() { Text = "Clear", Location = new Point(480, 200), Width = 90 };
        btnClear.Click += BtnClear_Click;
        this.Controls.Add(btnClear);

        dgvStudents = new DataGridView();
        dgvStudents.Location = new Point(20, 250);
        dgvStudents.Size = new Size(740, 280);
        dgvStudents.ReadOnly = true;
        dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStudents.AllowUserToAddRows = false;
        dgvStudents.CellClick += DgvStudents_CellClick;
        this.Controls.Add(dgvStudents);
    }

    private void LoadData()
    {
        try
        {
            DataTable dt = DatabaseHelper.GetAllStudents();
            dgvStudents.DataSource = dt;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error Loading Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (ValidateInput())
        {
            string gender = rbMale.Checked ? "Male" : "Female";
            decimal gpa = decimal.Parse(txtGPA.Text);

            try
            {
                DatabaseHelper.InsertStudent(txtFullName.Text, gender, cmbMajor.SelectedItem?.ToString() ?? "", gpa, dtpEnrollmentDate.Value);
                MessageBox.Show("Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void BtnUpdate_Click(object? sender, EventArgs e)
    {
        if (selectedStudentId == 0)
        {
            MessageBox.Show("Please select a student from the list to update.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (ValidateInput())
        {
            string gender = rbMale.Checked ? "Male" : "Female";
            decimal gpa = decimal.Parse(txtGPA.Text);

            try
            {
                DatabaseHelper.UpdateStudent(selectedStudentId, txtFullName.Text, gender, cmbMajor.SelectedItem?.ToString() ?? "", gpa, dtpEnrollmentDate.Value);
                MessageBox.Show("Student updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (selectedStudentId == 0)
        {
            MessageBox.Show("Please select a student from the list to delete.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult result = MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        
        if (result == DialogResult.Yes)
        {
            try
            {
                DatabaseHelper.DeleteStudent(selectedStudentId);
                MessageBox.Show("Student deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        ClearFields();
    }

    private void ClearFields()
    {
        txtFullName.Text = string.Empty;
        rbMale.Checked = true;
        cmbMajor.SelectedIndex = 0;
        txtGPA.Text = string.Empty;
        dtpEnrollmentDate.Value = DateTime.Today;
        selectedStudentId = 0;
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(txtFullName.Text))
        {
            MessageBox.Show("Full Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        decimal parsedGpa;
        if (!decimal.TryParse(txtGPA.Text, out parsedGpa))
        {
            MessageBox.Show("GPA must be a valid numeric value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (parsedGpa < 0.0m || parsedGpa > 4.0m)
        {
            MessageBox.Show("GPA must be between 0.0 and 4.0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        switch (cmbMajor.SelectedIndex)
        {
            case -1:
                MessageBox.Show("Please select a major.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            default:
                break;
        }

        return true;
    }

    private void DgvStudents_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
            selectedStudentId = Convert.ToInt32(row.Cells["Id"].Value);
            txtFullName.Text = row.Cells["FullName"].Value?.ToString();
            
            string gender = row.Cells["Gender"].Value?.ToString() ?? "Male";
            if (gender == "Female") rbFemale.Checked = true;
            else rbMale.Checked = true;

            cmbMajor.SelectedItem = row.Cells["Major"].Value?.ToString();
            txtGPA.Text = row.Cells["GPA"].Value?.ToString();
            
            if (DateTime.TryParse(row.Cells["EnrollmentDate"].Value?.ToString(), out DateTime date))
            {
                dtpEnrollmentDate.Value = date;
            }
        }
    }
}
