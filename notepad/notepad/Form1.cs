using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace notepad
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void yeniToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // RichTextBox içeriğini temizler
            richTextBox1.Clear();
            // Formun başlığını varsayılana ayarlar
            this.Text = "Not Defteri - Yeni Belge";
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Uygulamayı kapatır
            Application.Exit();
        }

        private void açToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // OpenFileDialog nesnesi oluştur
            OpenFileDialog openFileDialog = new OpenFileDialog();

            // Sadece txt uzantılı dosyaları göster
            openFileDialog.Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
            openFileDialog.Title = "Bir Metin Dosyası Açın";

            // Kullanıcı bir dosya seçip Tamam'a tıkladıysa
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Seçilen dosyanın yolunu al
                    string dosyaYolu = openFileDialog.FileName;

                    // Dosya içeriğini RichTextBox'a yükle
                    // Note: RichTextBox'un kendi LoadFile metodunu kullanmak daha güvenlidir.
                    richTextBox1.LoadFile(dosyaYolu, RichTextBoxStreamType.PlainText);

                    // Formun başlığını açılan dosya adıyla güncelle
                    this.Text = "Not Defteri - " + System.IO.Path.GetFileName(dosyaYolu);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya açılırken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void farklıKaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // SaveFileDialog nesnesi oluştur
            SaveFileDialog saveFileDialog = new SaveFileDialog();

            // Kayıt için varsayılan filtre ve başlık ayarları
            saveFileDialog.Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
            saveFileDialog.Title = "Dosyayı Kaydet";

            // Kullanıcı bir konum seçip Kaydet'e tıkladıysa
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Seçilen dosya yoluna metin içeriğini kaydet
                    richTextBox1.SaveFile(saveFileDialog.FileName, RichTextBoxStreamType.PlainText);

                    // Formun başlığını kaydedilen dosya adıyla güncelle
                    this.Text = "Not Defteri - " + System.IO.Path.GetFileName(saveFileDialog.FileName);

                    MessageBox.Show("Dosya başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya kaydedilirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void kaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Basit bir not defterinde ilk Kaydet her zaman Farklı Kaydet'i çağırır.
            farklıKaydetToolStripMenuItem_Click(sender, e);
        }

        private void kesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Cut();
        }

        private void kopyalaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void yapıştırToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }
    }
}
