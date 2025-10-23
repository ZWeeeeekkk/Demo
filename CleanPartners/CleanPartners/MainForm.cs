using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CleanPartners
{
    public partial class MainForm : Form
    {
        private Database database;

        public MainForm()
        {
            InitializeComponent();
            InitializeApplication();
        }

        private void InitializeApplication()
        {
            database = new Database();
            ApplyStyles();
            LoadPartners();
        }

        private void ApplyStyles()
        {
            this.Text = "Учет партнеров - Чистая Планета";
            this.BackColor = Color.White;
            this.Font = new Font("Franklin Gothic Medium", 9);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void LoadPartners()
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();
                DataTable partners = database.GetPartners();

                foreach (DataRow row in partners.Rows)
                {
                    Panel partnerPanel = CreatePartnerPanel(row);
                    flowLayoutPanel1.Controls.Add(partnerPanel);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки партнеров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreatePartnerPanel(DataRow partner)
        {
            Panel panel = new Panel();
            panel.Width = 450;
            panel.Height = 100;
            panel.BackColor = Color.FromArgb(0xE0, 0xFF, 0xFF);
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Margin = new Padding(5);
            panel.Cursor = Cursors.Hand;
            panel.Tag = partner["ID_партнера"];

            // Форматируем телефон
            string phone = partner["Телефон партнера"].ToString();
            if (!phone.StartsWith("+7") && phone.Length >= 10)
            {
                phone = $"+7 {phone.Substring(0, 3)} {phone.Substring(3, 3)} {phone.Substring(6, 2)} {phone.Substring(8)}";
            }

            Label label1 = new Label();
            label1.Text = $"{partner["Тип партнера"]} | {partner["Наименование партнера"]}";
            label1.Font = new Font("Franklin Gothic Medium", 10, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(0, 206, 209);
            label1.Location = new Point(10, 10);
            label1.AutoSize = true;

            Label label2 = new Label();
            label2.Text = partner["Руководитель"].ToString();
            label2.Font = new Font("Franklin Gothic Medium", 9);
            label2.Location = new Point(10, 35);
            label2.AutoSize = true;

            Label label3 = new Label();
            label3.Text = phone;
            label3.Font = new Font("Franklin Gothic Medium", 9);
            label3.Location = new Point(10, 55);
            label3.AutoSize = true;

            Label label4 = new Label();
            label4.Text = $"Рейтинг: {partner["Рейтинг"]}";
            label4.Font = new Font("Franklin Gothic Medium", 9, FontStyle.Bold);
            label4.ForeColor = Color.DarkBlue;
            label4.Location = new Point(350, 10);
            label4.AutoSize = true;

            panel.Controls.Add(label1);
            panel.Controls.Add(label2);
            panel.Controls.Add(label3);
            panel.Controls.Add(label4);

            panel.Click += PartnerPanel_Click;
            return panel;
        }

        private void PartnerPanel_Click(object sender, EventArgs e)
        {
            Panel panel = (Panel)sender;
            int partnerId = (int)panel.Tag;

            // Показываем меню выбора действия
            ContextMenuStrip contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Редактировать", null, (s, args) => EditPartner(partnerId));
            contextMenu.Items.Add("История услуг", null, (s, args) => ShowServiceHistory(partnerId));
            contextMenu.Show(panel, new Point(panel.Width / 2, panel.Height / 2));
        }

        private void EditPartner(int partnerId)
        {
            PartnerEditForm editForm = new PartnerEditForm(partnerId, database);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadPartners();
            }
        }

        private void ShowServiceHistory(int partnerId)
        {
            DataTable partnerData = database.GetPartnerById(partnerId);
            if (partnerData.Rows.Count > 0)
            {
                string partnerName = partnerData.Rows[0]["Наименование партнера"].ToString();
                ServiceHistoryForm historyForm = new ServiceHistoryForm(partnerId, partnerName, database);
                historyForm.ShowDialog();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PartnerEditForm editForm = new PartnerEditForm(0, database);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadPartners();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CostCalculationForm costForm = new CostCalculationForm();
            costForm.ShowDialog();
        }
    }
}