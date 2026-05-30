using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace StudentRegistration;

public partial class Form1 : Form
{
    private MenuStrip menuStrip;
    private ToolStripMenuItem fileMenu;
    private ToolStripMenuItem exitMenuItem;
    private ToolStripMenuItem manageMenu;
    private ToolStripMenuItem studentsMenuItem;
    private ToolStripMenuItem helpMenu;
    private ToolStripMenuItem aboutMenuItem;
    
    private Panel pnlDashboard;
    private Label lblDashboardTitle;
    private Label lblTotalStudents;
    private Label lblAverageGPA;
    
    private Button btnOpenManage;

    public Form1()
    {
        InitializeComponent();
        DatabaseHelper.InitializeDatabase();
        UpdateDashboard();
    }

    private void InitializeComponent()
    {
        this.Text = "Student Registration Dashboard";
        this.Size = new Size(600, 450);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.White;

        menuStrip = new MenuStrip();
        
        fileMenu = new ToolStripMenuItem("File");
        exitMenuItem = new ToolStripMenuItem("Exit");
        exitMenuItem.Click += (s, e) => Application.Exit();
        fileMenu.DropDownItems.Add(exitMenuItem);

        manageMenu = new ToolStripMenuItem("Manage");
        studentsMenuItem = new ToolStripMenuItem("Manage Students");
        studentsMenuItem.Click += OpenManageStudents_Click;
        manageMenu.DropDownItems.Add(studentsMenuItem);

        helpMenu = new ToolStripMenuItem("Help");
        aboutMenuItem = new ToolStripMenuItem("About");
        aboutMenuItem.Click += (s, e) => MessageBox.Show("Student Registration System\nDeveloped for Final Project", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        helpMenu.DropDownItems.Add(aboutMenuItem);

        menuStrip.Items.Add(fileMenu);
        menuStrip.Items.Add(manageMenu);
        menuStrip.Items.Add(helpMenu);
        this.MainMenuStrip = menuStrip;
        this.Controls.Add(menuStrip);

        pnlDashboard = new Panel();
        pnlDashboard.Location = new Point(50, 80);
        pnlDashboard.Size = new Size(480, 200);
        pnlDashboard.BorderStyle = BorderStyle.FixedSingle;
        pnlDashboard.BackColor = Color.WhiteSmoke;
        this.Controls.Add(pnlDashboard);

        lblDashboardTitle = new Label();
        lblDashboardTitle.Text = "System Dashboard Summary";
        lblDashboardTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        lblDashboardTitle.Location = new Point(20, 20);
        lblDashboardTitle.AutoSize = true;
        pnlDashboard.Controls.Add(lblDashboardTitle);

        lblTotalStudents = new Label();
        lblTotalStudents.Text = "Total Registered Students: 0";
        lblTotalStudents.Font = new Font("Segoe UI", 12);
        lblTotalStudents.Location = new Point(20, 70);
        lblTotalStudents.AutoSize = true;
        pnlDashboard.Controls.Add(lblTotalStudents);

        lblAverageGPA = new Label();
        lblAverageGPA.Text = "Average GPA: 0.00";
        lblAverageGPA.Font = new Font("Segoe UI", 12);
        lblAverageGPA.Location = new Point(20, 110);
        lblAverageGPA.AutoSize = true;
        pnlDashboard.Controls.Add(lblAverageGPA);

        btnOpenManage = new Button();
        btnOpenManage.Text = "Open Student Manager";
        btnOpenManage.Location = new Point(50, 310);
        btnOpenManage.Size = new Size(180, 40);
        btnOpenManage.BackColor = Color.SteelBlue;
        btnOpenManage.ForeColor = Color.White;
        btnOpenManage.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btnOpenManage.Click += OpenManageStudents_Click;
        this.Controls.Add(btnOpenManage);
    }

    private void OpenManageStudents_Click(object? sender, EventArgs e)
    {
        ManageStudentsForm manageForm = new ManageStudentsForm();
        manageForm.FormClosed += (s, args) => UpdateDashboard();
        manageForm.ShowDialog();
    }

    private void UpdateDashboard()
    {
        try
        {
            DataTable dt = DatabaseHelper.GetAllStudents();
            int totalStudents = dt.Rows.Count;
            lblTotalStudents.Text = $"Total Registered Students: {totalStudents}";

            decimal totalGpa = 0m;
            foreach (DataRow row in dt.Rows)
            {
                if (decimal.TryParse(row["GPA"].ToString(), out decimal gpa))
                {
                    totalGpa += gpa;
                }
            }

            if (totalStudents > 0)
            {
                decimal avgGpa = totalGpa / totalStudents;
                lblAverageGPA.Text = $"Average GPA: {avgGpa:F2}";
            }
            else
            {
                lblAverageGPA.Text = "Average GPA: 0.00";
            }
        }
        catch (Exception)
        {
            lblTotalStudents.Text = "Error loading data.";
            lblAverageGPA.Text = "";
        }
    }
}
