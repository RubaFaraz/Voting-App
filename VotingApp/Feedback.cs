using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace VotingApp
{
    public partial class Feedback : Form
    {
        private string current_cnic;
        public Feedback(string cnic)
        {
            InitializeComponent();
            current_cnic = cnic;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new StudentDB2DataContext())
                {
                    // Capture feedback text from a textbox
                    string feedbackText = textBox1.Text;

                    // Ensure feedback is not empty
                    if (string.IsNullOrWhiteSpace(feedbackText))
                    {
                        MessageBox.Show("Please provide your feedback before submitting.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    int id = GetUserIdFromCnic(current_cnic);
                    string name = GetUsernameFromCnic(current_cnic);
                    // Create a new feedback record
                    var newFeedback = new Feedback2 // Use the updated table name
                    {
                        UserId = id,
                        UserName = name,

                        FeedbackText = feedbackText,    // Feedback from the textbox
                        TimeSubmitted = DateTime.Now    // Current timestamp
                    };

                    // Insert feedback into the database
                    context.Feedback2s.InsertOnSubmit(newFeedback);
                    context.SubmitChanges();

                    MessageBox.Show("Thank you for your feedback!", "Feedback Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clear the form after submission
                    textBox1.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        private void LoadFeedbacks()
        {
            try
            {
                using (var context = new StudentDB2DataContext())
                {
                    // Retrieve feedbacks and materialize them into a plain list of objects
                    var feedbacks = context.Feedback2s
                        .OrderByDescending(f => f.FeedbackId)
                        .Select(f => new
                        {
                            f.FeedbackId,
                            f.UserId,
                            f.UserName,
                            f.FeedbackText,
                            f.TimeSubmitted
                        })
                        .ToList(); 

                    
                    dataGridView1.DataSource = feedbacks;

                    // optional
                    dataGridView1.Columns["FeedbackText"].HeaderText = "Feedback";
                  
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading feedbacks: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadFeedbacks();
        }

        private void Feedback_Load(object sender, EventArgs e)
        {
            string username = GetUsernameFromCnic(current_cnic);
            if (username != "null")
            {
                label1.Text = "Welcome : " + username.ToString() + " Please Share Your Feedback"; // Display the user ID (optional)
            }
            else
            {
                MessageBox.Show("User not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    }

    

    

