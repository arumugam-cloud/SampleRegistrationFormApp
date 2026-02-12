using Microsoft.Data.SqlClient;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=DESKTOP-GRHJ9MG\\SQLEXPRESS;Initial Catalog=RegistrationForm;Integrated Security=True;";
            string firstName = FirstName.Text;
            string lastName = LastName.Text;
            string email = EmailID.Text;
            string password = Password.Text;
            string confirmPass = ConfirmPassword.Text;
            string Gender = GenderUpDown.Text;
            string chkTOS = "";
            if (chkTermsOfService.Checked == true)
            {
                chkTOS = "Yes";
            }
            else
            {
                chkTOS = "No";
            }

            string insertQuery = "INSERT INTO Registration (firstName,lastName,email,password,confirmPass,Gender,chkTOS) VALUES (@FirstName, @LastName, @EmailID, @Password,@ConfirmPassword,@Gender,@TermsOfService)";


            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {

                        command.Parameters.AddWithValue("@FirstName", firstName);
                        command.Parameters.AddWithValue("@LastName", lastName);
                        command.Parameters.AddWithValue("@EmailID", email);
                        command.Parameters.AddWithValue("@Password", password);
                        command.Parameters.AddWithValue("@ConfirmPasswwordD", confirmPass);
                        command.Parameters.AddWithValue("@Gender", Gender);
                        command.Parameters.AddWithValue("@TermsOfService", chkTOS);
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                    }
                }
            }
            catch (SqlException ex)
            {

                MessageBox.Show("An error occurred: " + ex.Message);
            }

        }
    }


}


