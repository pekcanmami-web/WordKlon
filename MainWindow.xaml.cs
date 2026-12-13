using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using Microsoft.Win32;
using WordKlon.Services;

namespace WordKlon
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnNew_Click(object sender, RoutedEventArgs e)
        {
            Editor.Document = new FlowDocument();
        }

        private void BtnOpen_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog();
            dlg.Filter = "Desteklenen Tüm Belgeler|*.rtf;*.pdf;*.txt;*.html;*.htm;*.docx|All files (*.*)|*.*";
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    string password = "";
                    // Eğer açılacak dosya bizim kriptolu dosyalardansa şifre isteyeceğiz
                    string ilkSatir = File.Exists(dlg.FileName) ? File.ReadAllText(dlg.FileName, System.Text.Encoding.UTF8) : "";
                    
                    if (ilkSatir.StartsWith("[CRYPTED]"))
                    {
                        var pwdDlg = new PasswordDialog(this, "Bu belge şifreli kanka! Çözmek için şifreyi gir:");
                        if (pwdDlg.ShowDialog() == true)
                        {
                            password = pwdDlg.Password;
                        }
                    }

                    FileService.LoadRtf(Editor, dlg.FileName, password);
                }
                catch (System.Security.Cryptography.CryptographicException ex)
                {
                    MessageBox.Show(this, ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Stop);
                }
                catch (IOException ex)
                {
                    MessageBox.Show(this, "Dosya açılırken hata: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog();
            dlg.Filter = "Rich Text Format (*.rtf)|*.rtf|" +
                         "PDF Dosyası (*.pdf)|*.pdf|" +
                         "Düz Metin Belgesi (*.txt)|*.txt|" +
                         "Web Sayfası (*.html;*.htm)|*.html;*.htm|" +
                         "Microsoft Word Belgesi (*.docx)|*.docx|" +
                         "Tüm Dosyalar (*.*)|*.*";

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    // Her kayıt işleminden önce şifre soruyoruz (İstemeyen boş bırakır)
                    var pwdDlg = new PasswordDialog(this);
                    if (pwdDlg.ShowDialog() == true)
                    {
                        FileService.SaveRtf(Editor, dlg.FileName, pwdDlg.Password);
                    }
                }
                catch (IOException ex)
                {
                    MessageBox.Show(this, "Dosya kaydedilirken hata: " + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnPrint_Click(object sender, RoutedEventArgs e)
        {
            try { PrintService.Print(Editor); }
            catch (System.Exception ex) { MessageBox.Show(this, "Hata: " + ex.Message); }
        }

        private void BtnBold_Click(object sender, RoutedEventArgs e) { EditingCommands.ToggleBold.Execute(null, Editor); }
        private void BtnItalic_Click(object sender, RoutedEventArgs e) { EditingCommands.ToggleItalic.Execute(null, Editor); }
        private void BtnUnderline_Click(object sender, RoutedEventArgs e) { EditingCommands.ToggleUnderline.Execute(null, Editor); }
    }
}