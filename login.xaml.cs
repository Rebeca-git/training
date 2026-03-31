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

        private async Task LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (txt_username.Text == "" || txt_Password.Password == "")
            {

                await new Windows.UI.Popups.MessageDialog("Please enter both username and password.").ShowAsync();
                return;
            }
            SqlConnection conn = new SqlConnection(cs);
            conn.Open();
            SqlCommand cmd = new SqlCommand();
            //connect Query to database
            cmd.Connection = conn;
            cmd.CommandText = "SELECT*from login_tbl where UName'" + txt_username.Text + "' and passwd='" + txt_Password.Password;

            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                await new Windows.UI.Popups.MessageDialog("Login successful!").ShowAsync();
                return;
            }
            else
            {

                await new Windows.UI.Popups.MessageDialog("Login Credentials !").ShowAsync();
            }
        }
    }
}
