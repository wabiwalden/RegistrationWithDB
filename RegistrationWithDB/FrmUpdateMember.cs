using System;
using System.Windows.Forms;

namespace RegistrationWithDB
{
    public partial class FrmUpdateMember : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;

        // Raised after a confirmed update so FrmClubRegistration can refresh its DataGridView
        public event EventHandler MemberUpdated;

        public FrmUpdateMember(ClubRegistrationQuery query)
        {
            InitializeComponent();
            clubRegistrationQuery = query;
        }

        private void FrmUpdateMember_Load(object sender, EventArgs e)
        {
            cboGender.Items.AddRange(ClubRegistrationQuery.Genders);
            cboProgram.Items.AddRange(ClubRegistrationQuery.Programs);

            foreach (long id in clubRegistrationQuery.GetStudentIds())
                cboStudentId.Items.Add(id);

            btnConfirm.Enabled = false; // the Student ID has to be selected first
        }

        // Selecting a Student ID fills in every field
        private void cboStudentId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboStudentId.SelectedItem == null || !clubRegistrationQuery.SelectMember((long)cboStudentId.SelectedItem))
                return;

            txtLastName.Text = clubRegistrationQuery._LastName;
            txtFirstName.Text = clubRegistrationQuery._FirstName;
            txtMiddleName.Text = clubRegistrationQuery._MiddleName;
            txtAge.Text = clubRegistrationQuery._Age.ToString();

            // keep the saved value selectable even if it is not one of the listed choices
            if (!cboGender.Items.Contains(clubRegistrationQuery._Gender)) cboGender.Items.Add(clubRegistrationQuery._Gender);
            if (!cboProgram.Items.Contains(clubRegistrationQuery._Program)) cboProgram.Items.Add(clubRegistrationQuery._Program);
            cboGender.SelectedItem = clubRegistrationQuery._Gender;
            cboProgram.SelectedItem = clubRegistrationQuery._Program;

            btnConfirm.Enabled = true;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            int age;
            if (!int.TryParse(txtAge.Text.Trim(), out age) || age <= 0 ||
                txtFirstName.Text.Trim() == "" || txtLastName.Text.Trim() == "" ||
                cboGender.Text == "" || cboProgram.Text == "")
            {
                MessageBox.Show("Please complete Last name, First name, Age (numbers only), Gender and Program.",
                    "Incomplete details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clubRegistrationQuery.UpdateMember((long)cboStudentId.SelectedItem, txtFirstName.Text.Trim(), txtMiddleName.Text.Trim(),
                txtLastName.Text.Trim(), age, cboGender.Text, cboProgram.Text);

            MessageBox.Show("Member updated.", "Update Member", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (MemberUpdated != null)
                MemberUpdated(this, EventArgs.Empty);
        }
    }
}