using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bai5
{
    public partial class Form1 : Form

    {
        // Biến toàn cục – dùng chung cho tất cả các chức năng
        private string currentFileName = string.Empty;

        public Form1()
        {
            InitializeComponent();
        }

      

        private void cmbFont_Click(object sender, EventArgs e)
        {

            foreach (FontFamily fontFamily in new InstalledFontCollection().Families)
            {
                cmbFont.Items.Add(fontFamily.Name);
            }
            cmbFont.SelectedItem = "Tahoma";
        }

        private void cmbSize_Click(object sender, EventArgs e)
        {

            int[] sizeValues = new int[] { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            cmbSize.ComboBox.DataSource = sizeValues;
            cmbSize.SelectedItem = 14;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
            cmbFont_Click(sender, e);
            cmbSize_Click(sender, e);
            rtbVanBan.Font = new Font("Tahoma", 14, FontStyle.Regular);
        }

     

        private void mởTậpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbVanBan.Clear();
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.CheckFileExists = true;
            openFileDialog.CheckPathExists = true;
            openFileDialog.Filter = "Text files (*.txt)|*.txt|RichText files (*.rtf)|*.rtf";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string selectedFileName = openFileDialog.FileName;
                try
                {
                    if (Path.GetExtension(selectedFileName).Equals(".txt", StringComparison.OrdinalIgnoreCase))
                        rtbVanBan.LoadFile(selectedFileName, RichTextBoxStreamType.PlainText);
                    else
                        rtbVanBan.LoadFile(selectedFileName, RichTextBoxStreamType.RichText);

                    MessageBox.Show("Tập tin đã được mở thành công!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã xảy ra lỗi trong quá trình mở tập tin: " + ex.Message, "Lỗi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void CreateNewDocument()
        {
            // Xóa nội dung trong RichTextBox
            rtbVanBan.Clear();

            // Thiết lập lại font và size mặc định
            string defaultFont = "Tahoma";
            float defaultSize = 14;

            rtbVanBan.Font = new Font(defaultFont, defaultSize);

            // Gán lại ComboBox hiển thị đúng giá trị mặc định
            cmbFont.SelectedItem = defaultFont;
            cmbSize.SelectedItem = defaultSize;

            // Đặt con trỏ về đầu văn bản
            rtbVanBan.SelectionStart = 0;

            // Xóa tên file hiện tại (vì đây là văn bản mới)
            currentFileName = string.Empty;

            

            // (Tùy chọn) thông báo cho người dùng
            MessageBox.Show("Đã tạo văn bản mới với font Tahoma, cỡ chữ 14.",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            CreateNewDocument();
        }

        private void tạoVănBảnMớiCTRNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateNewDocument();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            SaveDocument();
        }

        private void lưuNộiDungVănToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveDocument();
        }

        // Hàm xử lý chung cho cả 2 nút
        private void SaveDocument()
        {
            try
            {
                if (string.IsNullOrEmpty(currentFileName))
                {
                    using (SaveFileDialog saveDialog = new SaveFileDialog())
                    {
                        saveDialog.Title = "Lưu văn bản";
                        saveDialog.Filter = " (*.rtf)|*.rtf";
                        saveDialog.DefaultExt = "rtf";

                        if (saveDialog.ShowDialog() == DialogResult.OK)
                        {
                            rtbVanBan.SaveFile(saveDialog.FileName);
                            currentFileName = saveDialog.FileName;
                            MessageBox.Show("Đã lưu văn bản thành công!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                else
                {
                    rtbVanBan.SaveFile(currentFileName);
                    MessageBox.Show("Văn bản đã được lưu thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu tập tin: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void toolStripButtonBold_Click(object sender, EventArgs e)
        {
            ChangeFontStyle(FontStyle.Bold);
        }

        private void toolStripButtonItalic_Click(object sender, EventArgs e)
        {
            ChangeFontStyle(FontStyle.Italic);
        }

        private void toolStripButtonUnderline_Click(object sender, EventArgs e)
        {
            ChangeFontStyle(FontStyle.Underline);
        }
    
     private void ChangeFontStyle(FontStyle style)
        {
            if (rtbVanBan.SelectionFont != null)
            {
                FontStyle newStyle = rtbVanBan.SelectionFont.Style;

                if (rtbVanBan.SelectionFont.Style.HasFlag(style))
                    newStyle &= ~style; // Bỏ định dạng
                else
                    newStyle |= style;  // Thêm định dạng

                rtbVanBan.SelectionFont = new Font(rtbVanBan.SelectionFont, newStyle);
            }
        }

        // --- Thay đổi font và size khi chọn ComboBox ---
        private void cboFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFont.SelectedItem != null)
                rtbVanBan.SelectionFont = new Font(cmbFont.SelectedItem.ToString(), rtbVanBan.SelectionFont.Size);
        }

        private void cboSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSize.SelectedItem != null)
                rtbVanBan.SelectionFont = new Font(rtbVanBan.SelectionFont.FontFamily, float.Parse(cmbSize.SelectedItem.ToString()));
        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;
            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                rtbVanBan.ForeColor = fontDlg.Color;
                rtbVanBan.Font = fontDlg.Font;
            }
        }
    }
}

    // Example: Call this method from a button or menu item event



