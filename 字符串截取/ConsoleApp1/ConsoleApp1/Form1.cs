using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ConsoleApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // 若程序目录下存在 sample.txt，则自动载入作为示例；否则保持空白等待粘贴。
            LoadSampleIfExists();
        }

        private void LoadSampleIfExists()
        {
            try
            {
                string samplePath = Path.Combine(AppContext.BaseDirectory, "sample.txt");
                if (File.Exists(samplePath))
                {
                    txtInput.Text = File.ReadAllText(samplePath);
                    lblStatus.Text = "已载入 sample.txt 示例数据";
                }
            }
            catch
            {
                // 示例文件读取失败时忽略，不影响正常使用
            }
        }

        private void btnConvert_Click(object? sender, EventArgs e)
        {
            try
            {
                string result = PlcConverter.Convert(txtInput.Text);
                txtOutput.Text = result;

                int lineCount = string.IsNullOrEmpty(result)
                    ? 0
                    : result.Replace("\r\n", "\n").Split('\n').Length;

                lblStatus.Text = $"转换完成，共 {lineCount} 行";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "转换失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCopy_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOutput.Text))
            {
                MessageBox.Show("没有可复制的结果，请先点击“转换”。");
                return;
            }

            Clipboard.SetText(txtOutput.Text);
            lblStatus.Text = "结果已复制到剪贴板";
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOutput.Text))
            {
                MessageBox.Show("没有可保存的结果，请先点击“转换”。");
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "CSV 文件 (*.csv)|*.csv|文本文件 (*.txt)|*.txt",
                FileName = "plc_result.csv",
                Title = "保存转换结果"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(dialog.FileName, txtOutput.Text, new UTF8Encoding(true));
                lblStatus.Text = $"已保存到：{dialog.FileName}";
            }
        }

        private void btnOpen_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "文本/PLC 程序文件 (*.txt;*.csv;*.st;*.awl)|*.txt;*.csv;*.st;*.awl|所有文件 (*.*)|*.*",
                Title = "打开 PLC 程序文件"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtInput.Text = File.ReadAllText(dialog.FileName);
                lblStatus.Text = $"已打开：{dialog.FileName}";
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            txtInput.Clear();
            txtOutput.Clear();
            lblStatus.Text = "已清空";
        }
    }
}
