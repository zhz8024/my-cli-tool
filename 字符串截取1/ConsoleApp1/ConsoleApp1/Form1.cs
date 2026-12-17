using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ConsoleApp1
{
    public partial class Form1 : Form
    {
        private List<Person> _persons = new List<Person>();

        public Form1()
        {
            InitializeComponent();
            LoadDefaultFileAndConvert();
        }

        /// <summary>
        /// 启动时按原控制台程序的方式查找项目根目录下的 111.txt（bin/Debug 向上三级），
        /// 找不到再尝试当前工作目录和程序目录。
        /// </summary>
        private void LoadDefaultFileAndConvert()
        {
            string? found = null;
            string baseDir = AppContext.BaseDirectory;

            string[] candidates =
            {
                Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "111.txt")),
                Path.Combine(Directory.GetCurrentDirectory(), "111.txt"),
                Path.Combine(baseDir, "111.txt")
            };

            foreach (string path in candidates)
            {
                if (File.Exists(path))
                {
                    found = path;
                    break;
                }
            }

            if (found != null)
            {
                try
                {
                    txtInput.Text = File.ReadAllText(found);
                    lblStatus.Text = $"已载入：{found}";
                    DoConvert();
                }
                catch (Exception ex)
                {
                    lblStatus.Text = "读取默认文件失败：" + ex.Message;
                }
            }
            else
            {
                lblStatus.Text = "未找到 111.txt，可点“打开文件”选择";
            }
        }

        private void DoConvert()
        {
            var (text, persons) = TokenConverter.Convert(txtInput.Text);
            txtOutput.Text = text;
            _persons = persons;

            int lineCount = string.IsNullOrEmpty(text)
                ? 0
                : text.Replace("\r\n", "\n").Split('\n').Length;

            lblStatus.Text = $"转换完成：{lineCount} 行，提取 {persons.Count} 条映射";
        }

        private void btnConvert_Click(object? sender, EventArgs e)
        {
            try
            {
                DoConvert();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "转换失败",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOpen_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "文本文件 (*.txt;*.csv;*.st;*.awl)|*.txt;*.csv;*.st;*.awl|所有文件 (*.*)|*.*",
                Title = "打开 PLC 程序文件"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtInput.Text = File.ReadAllText(dialog.FileName);
                lblStatus.Text = $"已打开：{dialog.FileName}";
                DoConvert();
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
                Filter = "文本文件 (*.txt)|*.txt|CSV 文件 (*.csv)|*.csv",
                FileName = "plc_result.txt",
                Title = "保存转换结果"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(dialog.FileName, txtOutput.Text, new UTF8Encoding(true));
                lblStatus.Text = $"已保存到：{dialog.FileName}";
            }
        }

        private void btnExportExcel_Click(object? sender, EventArgs e)
        {
            if (_persons.Count == 0)
            {
                MessageBox.Show("没有可导出的映射数据，请先点击“转换”。");
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Excel 工作簿 (*.xlsx)|*.xlsx",
                FileName = "ExportedCustomObjects.xlsx",
                Title = "导出 Excel"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                var book = new Aspose.Cells.Workbook();
                var sheet = book.Worksheets[0];

                // 与原控制台程序相同的导入方式：属性名 name/address，首行写列名。
                sheet.Cells.ImportCustomObjects(
                    (ICollection)_persons,
                    new[] { "name", "address" },
                    true, 0, 0, _persons.Count, true, null, false);

                book.Save(dialog.FileName);
                lblStatus.Text = $"已导出 {_persons.Count} 条到：{dialog.FileName}";

                MessageBox.Show(
                    $"已导出 {_persons.Count} 条映射到：\n{dialog.FileName}",
                    "导出成功",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message + "\n\n提示：Aspose.Cells 未授权时可能只生成部分数据或带评估水印。",
                    "导出 Excel 失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            txtInput.Clear();
            txtOutput.Clear();
            _persons = new List<Person>();
            lblStatus.Text = "已清空";
        }
    }
}
