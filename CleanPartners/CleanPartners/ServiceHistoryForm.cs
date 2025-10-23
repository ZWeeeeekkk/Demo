using System;
using System.Drawing;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace CleanPartners
{
    public partial class ServiceHistoryForm : Form
    {
        private Database database;
        private int partnerId;
        private string partnerName;

        public ServiceHistoryForm(int partnerId, string partnerName, Database database)
        {
            InitializeComponent();
            this.partnerId = partnerId;
            this.partnerName = partnerName;
            this.database = database;
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = $"История услуг - {partnerName}";
            this.BackColor = Color.White;
            this.Font = new Font("Franklin Gothic Medium", 9);
            this.Size = new Size(700, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            LoadServiceHistory();
        }

        private void LoadServiceHistory()
        {
            try
            {
                var history = database.GetPartnerServices(partnerId);
                dataGridView1.DataSource = history;

                label1.Text = $"История услуг партнера: {partnerName}";
                label2.Text = $"Всего записей: {history.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}