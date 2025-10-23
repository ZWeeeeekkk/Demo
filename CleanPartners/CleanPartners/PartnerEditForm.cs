using System;
using System.Drawing;
using System.Windows.Forms;

namespace CleanPartners
{
    public partial class PartnerEditForm : Form
    {
        private Database database;
        private int partnerId;

        public PartnerEditForm(int partnerId, Database database)
        {
            InitializeComponent();
            this.partnerId = partnerId;
            this.database = database;
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = partnerId == 0 ? "Добавление партнера" : "Редактирование партнера";
            this.BackColor = Color.White;
            this.Font = new Font("Franklin Gothic Medium", 9);
            this.Size = new Size(500, 400); // Увеличил размер формы
            this.StartPosition = FormStartPosition.CenterScreen;

            comboBox1.Items.AddRange(new string[] { "ИП", "ООО", "ЗАО" });

            if (partnerId > 0)
            {
                LoadPartnerData();
            }
        }

        private void LoadPartnerData()
        {
            try
            {
                var partnerData = database.GetPartnerById(partnerId);
                if (partnerData.Rows.Count > 0)
                {
                    var row = partnerData.Rows[0];
                    comboBox1.Text = row["Тип партнера"].ToString();
                    textBox1.Text = row["Наименование партнера"].ToString();
                    textBox2.Text = row["Руководитель"].ToString();

                    // Форматируем телефон
                    string phone = row["Телефон партнера"].ToString();
                    textBox3.Text = phone;

                    textBox4.Text = row["Электронная почта партнера"].ToString();
                    textBox5.Text = row["Юридический адрес партнера"].ToString();
                    textBox6.Text = row["ИНН"].ToString();
                    numericUpDown1.Value = Convert.ToInt32(row["Рейтинг"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ValidateData())
            {
                SavePartner();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("Выберите тип партнера", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите наименование партнера", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Введите ФИО руководителя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Введите телефон партнера", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }

            if (numericUpDown1.Value < 0)
            {
                MessageBox.Show("Рейтинг не может быть отрицательным", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numericUpDown1.Focus();
                return false;
            }

            return true;
        }

        private void SavePartner()
        {
            try
            {
                bool success;
                string phone = textBox3.Text.Replace("+7", "").Replace(" ", "").Replace("-", "");

                if (partnerId == 0)
                {
                    success = database.AddPartner(
                        comboBox1.Text,
                        textBox1.Text,
                        textBox2.Text,
                        phone,
                        textBox4.Text,
                        textBox5.Text,
                        textBox6.Text,
                        (int)numericUpDown1.Value
                    );
                }
                else
                {
                    success = database.UpdatePartner(
                        partnerId,
                        comboBox1.Text,
                        textBox1.Text,
                        textBox2.Text,
                        phone,
                        textBox4.Text,
                        textBox5.Text,
                        textBox6.Text,
                        (int)numericUpDown1.Value
                    );
                }

                if (success)
                {
                    MessageBox.Show("Данные успешно сохранены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при сохранении данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox3_Leave(object sender, EventArgs e)
        {
            // Автоматическое форматирование телефона
            string phone = textBox3.Text.Replace("+7", "").Replace(" ", "").Replace("-", "");
            if (phone.Length >= 10)
            {
                textBox3.Text = $"+7 {phone.Substring(0, 3)} {phone.Substring(3, 3)} {phone.Substring(6, 2)} {phone.Substring(8)}";
            }
        }
    }
}