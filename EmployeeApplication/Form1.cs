using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvEmployee.ColumnCount = 4;

            dgvEmployee.Columns[0].Name = "Employee ID";
            dgvEmployee.Columns[1].Name = "First Name";
            dgvEmployee.Columns[2].Name = "Last Name";
            dgvEmployee.Columns[3].Name = "Position";

        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee(
            txtEmpID.Text,
            txtFname.Text,
            txtLname.Text,
            txtPos.Text);

            dgvEmployee.Rows.Add(
            emp.EmpID,
            emp.FirstName,
            emp.LastName,
            emp.Position
            );

            txtEmpID.Clear();
            txtFname.Clear();
            txtLname.Clear();
            txtPos.Clear();
        }

        
    }
}
