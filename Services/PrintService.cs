using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows;

namespace WordKlon.Services
{
    public static class PrintService
    {
        public static void Print(RichTextBox editor)
        {
            var pd = new PrintDialog();
            if (pd.ShowDialog() == true)
            {
                var doc = editor.Document as IDocumentPaginatorSource;
                if (doc != null)
                {
                    pd.PrintDocument(doc.DocumentPaginator, "WordKlon Document");
                }
            }
        }
    }
}
