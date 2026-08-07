using ProjectPRG282.dataLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProjectPRG282.presentationLayer;

namespace ProjectPRG282
{
    public partial class Form1 : Form
    {
        fileHandler handler = new fileHandler();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {

            Console.WriteLine("View All button clicked");
            displayAllMembers();
        }

        private void displayAllMembers()
        {
            List<string[]> members = handler.fileGettingMembers();

            DataTable dt = new DataTable();

            Console.WriteLine("Created datatable");

            dt.Columns.Add("Hero ID");
            dt.Columns.Add("Age");
            dt.Columns.Add("Name");
            dt.Columns.Add("Super Power");
            dt.Columns.Add("Exam Score");
            dt.Columns.Add("Rank");
            dt.Columns.Add("Threat Level");

            Console.WriteLine("Added columns to datatable");

            foreach (string[] member in members)
            {
                dt.Rows.Add(member);
            }

            Console.WriteLine("Added rows to datatable");

            dgvMembers.DataSource = dt;

            Console.WriteLine("Set datagridview datasource to datatable");

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            validation validation = new validation();

            bool check1 = validation.IsEmpty(txtHeroID, txtName, txtAge, txtSuperPower, txtExamScore);
            bool check2 = validation.IsNumeric(txtHeroID, txtAge, txtExamScore);

            //This looks weird but its to make sure both checks are true before moving on to the next validation
            //Since the numeric check will cause a syntax error if the fields are empty
            //So at first it may look confusing but its necessary
            if (check1 == true && check2 == true)
            {
                bool check3 = validation.IsWithinRange(txtAge, txtExamScore);
                if (check3 == true)
                {
                    Console.WriteLine("Register button clicked");
                    string ID = txtHeroID.Text;
                    string name = txtName.Text;
                    string age = txtAge.Text;
                    string superPower = txtSuperPower.Text;
                    string examScore = txtExamScore.Text;

                    Console.WriteLine("Attempting to add member to file");

                    handler.fileAddingMemeber(Int32.Parse(ID), Int32.Parse(age), name, superPower, Int32.Parse(examScore));

                    txtHeroID.Text = "";
                    txtName.Text = "";
                    txtAge.Text = "";
                    txtSuperPower.Text = "";
                    txtExamScore.Text = "";

                    MessageBox.Show("Member added successfully.");
                    displayAllMembers();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            validation validation = new validation();

            bool check1 = validation.IsEmpty(txtHeroID, txtName, txtAge, txtSuperPower, txtExamScore);

            if (check1 == true)
            {
                string ID = txtHeroID.Text;

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this row?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    handler.fileRemovingMemeber(Int32.Parse(ID));
                    MessageBox.Show("Row deleted successfully.");
                }
                displayAllMembers();
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            validation validation = new validation();

            bool check1 = validation.IsEmpty(txtHeroID, txtName, txtAge, txtSuperPower, txtExamScore);
            bool check2 = validation.IsNumeric(txtHeroID, txtAge, txtExamScore);

            //This looks weird but its to make sure both checks are true before moving on to the next validation
            //Since the numeric check will cause a syntax error if the fields are empty
            //So at first it may look confusing but its necessary
            if (check1 == true && check2 == true)
            {
                bool check3 = validation.IsWithinRange(txtAge, txtExamScore);
                if (check3 == true)
                {
                    Console.WriteLine("Update button clicked");

                    string ID = txtHeroID.Text;
                    string name = txtName.Text;
                    string age = txtAge.Text;
                    string superPower = txtSuperPower.Text;
                    string examScore = txtExamScore.Text;

                    handler.fileUpdatingMember(Int32.Parse(ID), name, Int32.Parse(age), superPower, Int32.Parse(examScore));
                    MessageBox.Show("Member information has been succesfully updated.");
                    displayAllMembers();
                }
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Search button clicked");
            SummaryReport summaryReport = new SummaryReport();
            summaryReport.Show();
        }

        private void dgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string heroID = dgvMembers.Rows[e.RowIndex].Cells[0].Value.ToString();
            string age = dgvMembers.Rows[e.RowIndex].Cells[1].Value.ToString();
            string name = dgvMembers.Rows[e.RowIndex].Cells[2].Value.ToString();
            string superPower = dgvMembers.Rows[e.RowIndex].Cells[3].Value.ToString();
            string examScore = dgvMembers.Rows[e.RowIndex].Cells[4].Value.ToString();

            txtHeroID.Text = heroID;
            txtAge.Text = age;
            txtName.Text = name;
            txtSuperPower.Text = superPower;
            txtExamScore.Text = examScore;
        }
    }
}
