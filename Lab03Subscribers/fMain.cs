using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab03Subscribers
{
    public partial class fMain : Form
    {
        private TextBox tbSubscribersInfo;
        private Button btnAddSubscriber;
        private Button btnClose;

        public fMain()
        {
            InitializeComponent();
            SetupUi();
        }

        private void fMain_Load(object sender, EventArgs e)
        {
            // можна залишити порожнім
        }

        private void SetupUi()
        {
            this.Name = "fMain";
            this.Text = "Лабораторна №3";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.ClientSize = new Size(900, 450);
            this.Load += new EventHandler(fMain_Load);

            // ===== TextBox для списку абонентів =====
            tbSubscribersInfo = new TextBox();
            tbSubscribersInfo.Name = "tbSubscribersInfo";
            tbSubscribersInfo.Multiline = true;
            tbSubscribersInfo.ReadOnly = true;
            tbSubscribersInfo.ScrollBars = ScrollBars.Vertical;
            tbSubscribersInfo.Location = new Point(10, 10);
            tbSubscribersInfo.Size = new Size(650, 400);
            this.Controls.Add(tbSubscribersInfo);

            // ===== Кнопка "Додати абонента" =====
            btnAddSubscriber = new Button();
            btnAddSubscriber.Name = "btnAddSubscriber";
            btnAddSubscriber.Text = "Додати абонента";
            btnAddSubscriber.Size = new Size(180, 30);
            btnAddSubscriber.Location = new Point(700, 10);
            btnAddSubscriber.Click += BtnAddSubscriber_Click;
            this.Controls.Add(btnAddSubscriber);

            // ===== Кнопка "Закрити" =====
            btnClose = new Button();
            btnClose.Name = "btnClose";
            btnClose.Text = "Закрити";
            btnClose.Size = new Size(180, 30);
            btnClose.Location = new Point(700, 50);
            btnClose.Click += (s, e) => Application.Exit();
            this.Controls.Add(btnClose);
        }

        private void BtnAddSubscriber_Click(object sender, EventArgs e)
        {
            Subscriber s = new Subscriber();
            fSubscriber form = new fSubscriber(s);

            if (form.ShowDialog() == DialogResult.OK)
            {
                tbSubscribersInfo.Text +=
                    $"Абонент: {s.FullName}{Environment.NewLine}" +
                    $"Телефон: {s.PhoneNumber}, оператор: {s.Operator}{Environment.NewLine}" +
                    $"Тариф: {s.Tariff}, хвилин/міс: {s.CallMinutesPerMonth}, " +
                    $"абонплата: {s.MonthlyFee:0.00} грн, 1 хв = {s.GetCostPerMinute():0.00} грн{Environment.NewLine}" +
                    $"Адреса: {s.Address}{Environment.NewLine}" +
                    $"Інтернет: {(s.HasInternet ? "є" : "немає")}, " +
                    $"міжнародний зв'язок: {(s.HasInternationalCalls ? "є" : "немає")}{Environment.NewLine}" +
                    Environment.NewLine;   // порожній рядок між абонентами
            }
        }
    }
}
