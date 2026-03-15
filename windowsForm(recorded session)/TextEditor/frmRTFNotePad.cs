using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace RTFNotePad
{
    public class frmRTFNotePad : Form
    {
        private Button btnOpen;
        private Button btnSave;
        private Button btnClose;
        private Button btnFont;
        private Button btnColor;
        private Button btnCust;
        private RichTextBox rtbEditor;

        public frmRTFNotePad()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.btnOpen = new Button();
            this.btnSave = new Button();
            this.btnClose = new Button();
            this.btnFont = new Button();
            this.btnColor = new Button();
            this.btnCust = new Button();
            this.rtbEditor = new RichTextBox();

            this.SuspendLayout();

            this.Text = "frmRTFNotePad";
            this.Size = new Size(520, 420);
            this.MinimumSize = new Size(400, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = SystemColors.Control;

            btnOpen.Text = "Open";
            btnOpen.Location = new Point(8, 8);
            btnOpen.Size = new Size(75, 26);
            btnOpen.Click += BtnOpen_Click;

            btnSave.Text = "Save";
            btnSave.Size = new Size(75, 26);
            btnSave.Anchor = AnchorStyles.Top;
            btnSave.Click += BtnSave_Click;

            btnClose.Text = "Close";
            btnClose.Size = new Size(75, 26);
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.Click += BtnClose_Click;

            rtbEditor.Location = new Point(8, 42);
            rtbEditor.Anchor = AnchorStyles.Top | AnchorStyles.Bottom
                                 | AnchorStyles.Left | AnchorStyles.Right;
            rtbEditor.Text = "TYPE HERE";
            rtbEditor.Font = new Font("Courier New", 10f);
            rtbEditor.BorderStyle = BorderStyle.FixedSingle;
            rtbEditor.BackColor = Color.White;
            rtbEditor.ForeColor = Color.Black;

            btnFont.Text = "Font";
            btnFont.Size = new Size(75, 26);
            btnFont.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnFont.Click += BtnFont_Click;

            btnColor.Text = "Color";
            btnColor.Size = new Size(75, 26);
            btnColor.Anchor = AnchorStyles.Bottom;
            btnColor.Click += BtnColor_Click;

            btnCust.Text = "Cust";
            btnCust.Size = new Size(75, 26);
            btnCust.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCust.Click += BtnCust_Click;

            this.Controls.AddRange(new Control[]
            {
                btnOpen, btnSave, btnClose,
                rtbEditor,
                btnFont, btnColor, btnCust
            });

            this.ResumeLayout(false);

            this.Load += (s, e) => PositionControls();
            this.Resize += (s, e) => PositionControls();
        }

        private void PositionControls()
        {
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            btnOpen.Location = new Point(8, 8);
            btnSave.Location = new Point((w - btnSave.Width) / 2, 8);
            btnClose.Location = new Point(w - btnClose.Width - 8, 8);

            rtbEditor.Location = new Point(8, 42);
            rtbEditor.Size = new Size(w - 16, h - 42 - 42);

            int bottomY = h - btnFont.Height - 8;
            btnFont.Location = new Point(8, bottomY);
            btnColor.Location = new Point((w - btnColor.Width) / 2, bottomY);
            btnCust.Location = new Point(w - btnCust.Width - 8, bottomY);
        }


        private void BtnOpen_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "RTF Files (*.rtf)|*.rtf|Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    if (Path.GetExtension(dlg.FileName).Equals(".rtf", StringComparison.OrdinalIgnoreCase))
                        rtbEditor.LoadFile(dlg.FileName, RichTextBoxStreamType.RichText);
                    else
                        rtbEditor.LoadFile(dlg.FileName, RichTextBoxStreamType.PlainText);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error opening file:\n" + ex.Message, "Open Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog
            {
                Filter = "RTF Files (*.rtf)|*.rtf|Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                DefaultExt = "rtf"
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    if (Path.GetExtension(dlg.FileName).Equals(".rtf", StringComparison.OrdinalIgnoreCase))
                        rtbEditor.SaveFile(dlg.FileName, RichTextBoxStreamType.RichText);
                    else
                        rtbEditor.SaveFile(dlg.FileName, RichTextBoxStreamType.PlainText);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving file:\n" + ex.Message, "Save Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnClose_Click(object sender, EventArgs e) => this.Close();

        private void BtnFont_Click(object sender, EventArgs e)
        {
            using var dlg = new FontDialog
            {
                Font = rtbEditor.SelectionFont ?? rtbEditor.Font,
                ShowEffects = true
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                if (rtbEditor.SelectionLength > 0)
                    rtbEditor.SelectionFont = dlg.Font;
                else
                    rtbEditor.Font = dlg.Font;
            }
        }

        private void BtnColor_Click(object sender, EventArgs e)
        {
            using var dlg = new ColorDialog
            {
                Color = rtbEditor.SelectionColor != Color.Empty
                        ? rtbEditor.SelectionColor
                        : rtbEditor.ForeColor
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                if (rtbEditor.SelectionLength > 0)
                    rtbEditor.SelectionColor = dlg.Color;
                else
                    rtbEditor.ForeColor = dlg.Color;
            }
        }

        private void BtnCust_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Custom action – wire up your own logic here.",
                            "Cust", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }       
    
}