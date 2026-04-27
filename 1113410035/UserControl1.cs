using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace _1113410035
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
            comboBox1.Items.Clear();
            comboBox1.Items.Add("本國籍");
            comboBox1.Items.Add("外國籍");
            comboBox1.SelectedIndex = 0;

            checkedListBox1.Items.Clear();
            checkedListBox1.Items.Add("打球");
            checkedListBox1.Items.Add("上網");
            checkedListBox1.Items.Add("打遊戲");
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            // 檢查電子郵件 (假設是 textBox4)
            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("電子郵件欄位尚未填寫！");
                return;
            }// --- 1. 完整性檢查 (針對各欄位逐一判斷) ---

            // 檢查姓名 (textBox1)
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("姓名欄位尚未填寫！");
                return;
            }

            // 取得 RadioButton 性別 (需確認 groupBox1 內確實有 RadioButton)
            var selectedGender = groupBox1.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked);
            // 檢查性別 (RadioButton)
            if (selectedGender == null)
            {
                MessageBox.Show("請選擇性別！");
                return;
            }

            // 檢查通訊地址 (假設是 textBox2，請根據您的介面編號修改)
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("通訊地址欄位尚未填寫！");
                return;
            }

            // 檢查電話號碼 (假設是 textBox3)
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("電話號碼欄位尚未填寫！");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("電子郵件欄位尚未填寫！");
                return;
            }

            // --- 2. 整合輸出資料 ---
            StringBuilder result = new StringBuilder();
            result.AppendLine($"姓名：{textBox1.Text}");

            result.AppendLine($"性別：{(selectedGender != null ? selectedGender.Text : "未選擇")}");

            result.AppendLine($"生日：{dateTimePicker1.Value.ToShortDateString()}");
            result.AppendLine($"國籍：{comboBox1.SelectedItem}");

            // 取得選取的興趣
            string hobbies = string.Join(", ", checkedListBox1.CheckedItems.Cast<string>());
            result.AppendLine($"興趣：{(string.IsNullOrEmpty(hobbies) ? "無" : hobbies)}");

            result.AppendLine($"備註：{textBox5.Text}");
            result.AppendLine("-----------------------------");

            // --- 3. 確保輸出到 textBox6 ---
            textBox6.SelectionStart = textBox6.TextLength; // 移動游標到最後
            textBox6.AppendText(result.ToString());        // 加入資料 
            textBox6.ScrollToCaret();                      // 自動捲動到最新一筆
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 檢查使用者是否有輸入文字
            if (!string.IsNullOrWhiteSpace(textBox7.Text))
            {
                // 將 TextBox 中的文字新增到 CheckedListBox 項目中
                checkedListBox1.Items.Add(textBox7.Text);

                // 新增完後清空輸入框，方便下次輸入
                textBox7.Clear();
            }
            else
            {
                MessageBox.Show("請輸入想要新增的興趣名稱。");
            }
        }
    }
}