using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace WordKlon.Services
{
    public static class FileService
    {
        public static void SaveRtf(RichTextBox editor, string path, string password = "")
        {
            var range = new TextRange(editor.Document.ContentStart, editor.Document.ContentEnd);

            // 1. PDF SEÇİLDİYSE
            if (path.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    string metin = range.Text;
                    using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
                    {
                        Document doc = new Document(PageSize.A4, 50, 50, 50, 50);
                        PdfWriter writer = PdfWriter.GetInstance(doc, fs);

                        if (!string.IsNullOrEmpty(password))
                        {
                            byte[] userPassword = System.Text.Encoding.UTF8.GetBytes(password);
                            byte[] ownerPassword = System.Text.Encoding.UTF8.GetBytes("gizli_anahtar");
                            writer.SetEncryption(userPassword, ownerPassword, PdfWriter.ALLOW_PRINTING, PdfWriter.ENCRYPTION_AES_128);
                        }

                        doc.Open();
                        Font font = FontFactory.GetFont(FontFactory.HELVETICA, 12);
                        doc.Add(new iTextSharp.text.Paragraph(metin, font));
                        doc.Close();
                    }
                    MessageBox.Show("PDF başarıyla mühürlendi! 🔒");
                }
                catch (Exception ex) { MessageBox.Show("PDF Hata: " + ex.Message); }
            }
            // 2. TXT SEÇİLDİYSE
            else if (path.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            {
                string sifreliMetin = CryptoService.Encrypt(range.Text, password);
                File.WriteAllText(path, sifreliMetin, System.Text.Encoding.UTF8);
                MessageBox.Show("Düz metin şifreli olarak kaydedildi! 🔒");
            }
            // 3. HTML SEÇİLDİYSE
            else if (path.EndsWith(".html", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".htm", StringComparison.OrdinalIgnoreCase))
            {
                string html = $"<html><head><meta charset=\"utf-8\"></head><body><p>{System.Net.WebUtility.HtmlEncode(range.Text).Replace("\r\n", "<br>")}</p></body></html>";
                string sifreliHtml = CryptoService.Encrypt(html, password);
                File.WriteAllText(path, sifreliHtml, System.Text.Encoding.UTF8);
                MessageBox.Show("HTML şifreli olarak kaydedildi! 🔒");
            }
            // 4. RTF (zengin metin) SEÇİLDİYSE
            else
            {
                using var ms = new MemoryStream();
                range.Save(ms, DataFormats.Rtf);
                string rtfString = System.Text.Encoding.UTF8.GetString(ms.ToArray());
                
                if (!string.IsNullOrEmpty(password))
                {
                    string sifreliRtf = CryptoService.Encrypt(rtfString, password);
                    File.WriteAllText(path, sifreliRtf, System.Text.Encoding.UTF8);
                    MessageBox.Show("Belge şifreli olarak kilitlendi! 🔒");
                }
                else
                {
                    using var fs = new FileStream(path, FileMode.Create);
                    range.Save(fs, DataFormats.Rtf);
                    MessageBox.Show("Belge şifresiz kaydedildi.");
                }
            }
        }

        public static void LoadRtf(RichTextBox editor, string path, string password = "")
        {
            string dosyaIcerigi = File.ReadAllText(path, System.Text.Encoding.UTF8);

            // Eğer dosya şifreliyse çözmeye çalışıyoruz
            if (CryptoService.IsEncrypted(dosyaIcerigi))
            {
                string cozulenIcerik = CryptoService.Decrypt(dosyaIcerigi, password);
                
                // Çözülen içerik RTF mi yoksa düz metin mi anlıyoruz
                if (cozulenIcerik.StartsWith(@"{\rtf"))
                {
                    var range = new TextRange(editor.Document.ContentStart, editor.Document.ContentEnd);
                    using var ms = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(cozulenIcerik));
                    range.Load(ms, DataFormats.Rtf);
                }
                else
                {
                    var range = new TextRange(editor.Document.ContentStart, editor.Document.ContentEnd);
                    range.Text = cozulenIcerik;
                }
            }
            else
            {
                // Şifresiz normal dosyayı eski usul aç
                var range = new TextRange(editor.Document.ContentStart, editor.Document.ContentEnd);
                if (path.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
                {
                    range.Text = dosyaIcerigi;
                }
                else
                {
                    using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);
                    range.Load(fs, DataFormats.Rtf);
                }
            }
        }
    }
}