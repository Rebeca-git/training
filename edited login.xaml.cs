using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace QuizApplication_Rebeca
{
    
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class Login : Page
    {
        string cs = @"Data Source=DESKTOP-JMR591K\SQLEXPRESS;Initial Catalog=QuizApp_RebecaJoseph;User ID=Rebeca;Password=4444;Encrypt=False";
        public Login()
        {
            this.InitializeComponent();
        }

       private async void LoginButton_Click(object sender, RoutedEventArgs e)
{
    if (string.IsNullOrWhiteSpace(txt_username.Text) || string.IsNullOrWhiteSpace(txt_Password.Password))
    {
        await new Windows.UI.Popups.MessageDialog("Please enter both username and password.").ShowAsync();
        return;

    }

    try
    {
        using (SqlConnection conn = new SqlConnection(cs))
        {
            conn.Open();
            // Use @ placeholders for your variables
            string query = "SELECT * FROM QuizApp_LoginDB WHERE Student_Name = @Student_Name AND Student_Password = @Student_Password";
            
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                // Map the UI values to the placeholders
                cmd.Parameters.AddWithValue("@Student_Name", txt_username.Text);
                cmd.Parameters.AddWithValue("@Student_Password", txt_Password.Password);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        await new Windows.UI.Popups.MessageDialog("Login successful!").ShowAsync();
                        // Navigate to your next page here, e.g.:
                        this.Frame.Navigate(typeof(MainPage));
                    }
                    else
                    {
                        await new Windows.UI.Popups.MessageDialog("Invalid Login Credentials!").ShowAsync();
                    }
                }
            }
        }
    }
    catch (Exception ex)
    {
        await new Windows.UI.Popups.MessageDialog("Error: " + ex.Message).ShowAsync();
    }
}
    }
}
