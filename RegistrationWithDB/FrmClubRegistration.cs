using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RegistrationWithDB
{
    public partial class FrmClubRegistration : Form
    {
        // Table 3
        private ClubRegistrationQuery clubRegistrationQuery;
        private int ID, Age, count;
        private string FirstName, MiddleName, LastName, Gender, Program;
        private long StudentId;

        public FrmClubRegistration()
        {
            InitializeComponent();
        }

        // Step 11
        private void FrmClubRegistration_Load(object sender, EventArgs e)
        {
            cboGender.Items.AddRange(ClubRegistrationQuery.Genders);
            cboProgram.Items.AddRange(ClubRegistrationQuery.Programs);

            try
            {
                clubRegistrationQuery = new ClubRegistrationQuery();
                clubRegistrationQuery.CreateDatabaseIfMissing();
                count = clubRegistrationQuery.GetLastId();
                RefreshListOfClubMembers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot open ClubDB. Make sure SqlLocalDB 2017 is installed.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        // Step 10
        private void RefreshListOfClubMembers()
        {
            clubRegistrationQuery.DisplayList();
            dataGridView.DataSource = clubRegistrationQuery.bindingSource;

            // give the long Program text more room than Age and Gender
            dataGridView.Columns["Age"].FillWeight = 40;
            dataGridView.Columns["Gender"].FillWeight = 60;
            dataGridView.Columns["Program"].FillWeight = 190;
        }

        // Step 12: next ID = last ID + 1 for every transaction
        private int RegistrationID()
        {
            count++;
            return count;
        }

        // Step 13
        private void btnRegister_Click(object sender, EventArgs e)
        {
            FirstName = txtFirstName.Text.Trim();
            MiddleName = txtMiddleName.Text.Trim();
            LastName = txtLastName.Text.Trim();
            Gender = cboGender.Text;
            Program = cboProgram.Text;

            if (!long.TryParse(txtStudentId.Text.Trim(), out StudentId) || StudentId <= 0 ||
                !int.TryParse(txtAge.Text.Trim(), out Age) || Age <= 0 ||
                FirstName == "" || LastName == "" || Gender == "" || Program == "")
            {
                MessageBox.Show("Please enter a Student ID (numbers only), Last name, First name, Age (numbers only), Gender and Program.",
                    "Incomplete details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ID = RegistrationID();
                clubRegistrationQuery.RegisterStudent(ID, StudentId, FirstName, MiddleName, LastName, Age, Gender, Program);
                MessageBox.Show("Student registered.", "Club Registration", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshListOfClubMembers();
            }
            catch (SqlException ex)
            {
                count--; // nothing was saved, so give the ID back
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("This Student ID is already registered.", "Club Registration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Step 14
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshListOfClubMembers();
        }

        // Challenge: open FrmUpdateMember; when a change is confirmed, the grid here is refreshed
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (FrmUpdateMember frmUpdateMember = new FrmUpdateMember(clubRegistrationQuery))
            {
                frmUpdateMember.MemberUpdated += (s, args) => RefreshListOfClubMembers();
                frmUpdateMember.ShowDialog(this);
            }
        }
    }
}