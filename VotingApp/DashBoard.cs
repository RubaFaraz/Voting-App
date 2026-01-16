using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VotingApp
{
    public partial class DashBoard : Form
    {
        private string currentUserCnic;
        
        public DashBoard(string cnic)
        {
            InitializeComponent();
            currentUserCnic = cnic;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            int studentId = GetUserIdFromCnic(currentUserCnic);
            if (studentId != -1)
            {
                // Open the Vote Form and pass the studentId
                VotingForm f = new VotingForm(studentId);
                f.ShowDialog();  // Open the voting form
                       // Hide the dashboard form
            }
            else
            {
                MessageBox.Show("Unable to retrieve your ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

           

        }

        private void DashBoard_Load(object sender, EventArgs e)
        {
            // Fetch user Id based on the CNIC
            int userId = GetUserIdFromCnic(currentUserCnic);
            string username=GetUsernameFromCnic(currentUserCnic);
            if (userId != -1)
            {
                label1.Text = "Welcome : " + username.ToString(); // Display the user ID (optional)
            }
            else
            {
                MessageBox.Show("User not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private int GetUserIdFromCnic(string cnic)
        {
            try
            {
                using (var context = new StudentDB2DataContext())
                {
                    var user = context.registerations.SingleOrDefault(r => r.cnic == cnic);
                    if (user != null)
                    {
                        return user.Id;  // Return the user ID from the registrations table
                    }
                    else
                    {
                        return -1;  // Return -1 if user not found
                    }
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;  // Return -1 in case of error
            }
        }
        private string GetUsernameFromCnic(string cnic)
        {
            try
            {
                using (var context = new StudentDB2DataContext())
                {
                    var user = context.registerations.SingleOrDefault(r => r.cnic == cnic);
                    if (user != null)
                    {
                        return user.name;  // Return the user ID from the registrations table
                    }
                    else
                    {
                        return "a";  // Return -1 if user not found
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "a";  // Return -1 in case of error
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Winners w = new Winners();
            w.Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {



            int studentId = GetUserIdFromCnic(currentUserCnic);
            if (studentId != -1)
            {
                Feedback feedback = new Feedback(currentUserCnic);

                feedback.Show();
               
            }
            else
            {
                MessageBox.Show("Unable to retrieve your ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Candidateinfo f=new Candidateinfo();
            f.Show();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            int studentId = GetUserIdFromCnic(currentUserCnic);
            if (studentId != -1)
            {
                // Open the Vote Form and pass the studentId
                Updateinfo f = new Updateinfo(studentId);
                f.ShowDialog();  // Open the voting form
                                 // Hide the dashboard form
            }
            else
            {
                MessageBox.Show("Unable to retrieve your ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            UpcomingElection u=new UpcomingElection(12);
            u.Show();
            
        }
    }
}
