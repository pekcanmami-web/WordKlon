using System.Windows;

namespace WordKlon
{
    public partial class PasswordDialog : Window
    {
        public string Password => TxtPassword.Password;

        // string yerine string? yazarak null gelebileceğini C#'a açıkça söyledik, uyarıyı kestik
        public PasswordDialog(Window owner, string? message = null)
        {
            InitializeComponent();
            this.Owner = owner;
            if (message != null)
            {
                LblMessage.Text = message;
            }
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }
    }
}