using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab03Subscribers
{
    public partial class fSubscriber : Form
    {
        public Subscriber TheSubscriber;

        TextBox tbFullName, tbPhone, tbOperator, tbTariff, tbMinutes, tbFee, tbAddress;
        CheckBox chbInternet, chbInternational;
        Button btnOk, btnCancel;

        public fSubscriber(Subscriber s)
        {
            TheSubscriber = s;
            InitializeComponent();
            SetupUi();
            LoadDataFromSubscriber();
        }

        private void SetupUi()
        {
            this.Text = "Дані про абонента";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(430, 340);
            this.MaximizeBox = false;

            int labelX = 10;
            int textX = 160;
            int y = 20;
            int dy = 30;

            Label lblFullName = new Label() { Text = "ПІБ:", Location = new Point(labelX, y), AutoSize = true };
            tbFullName = new TextBox() { Location = new Point(textX, y - 3), Width = 240 };
            y += dy;

            Label lblPhone = new Label() { Text = "Телефон:", Location = new Point(labelX, y), AutoSize = true };
            tbPhone = new TextBox() { Location = new Point(textX, y - 3), Width = 240 };
            y += dy;

            Label lblOperator = new Label() { Text = "Оператор:", Location = new Point(labelX, y), AutoSize = true };
            tbOperator = new TextBox() { Location = new Point(textX, y - 3), Width = 240 };
            y += dy;

            Label lblTariff = new Label() { Text = "Тариф:", Location = new Point(labelX, y), AutoSize = true };
            tbTariff = new TextBox() { Location = new Point(textX, y - 3), Width = 240 };
            y += dy;

            Label lblMinutes = new Label() { Text = "Хвилин/міс.:", Location = new Point(labelX, y), AutoSize = true };
            tbMinutes = new TextBox() { Location = new Point(textX, y - 3), Width = 100 };
            y += dy;

            Label lblFee = new Label() { Text = "Абонплата, грн:", Location = new Point(labelX, y), AutoSize = true };
            tbFee = new TextBox() { Location = new Point(textX, y - 3), Width = 100 };
            y += dy;

            Label lblAddress = new Label() { Text = "Адреса:", Location = new Point(labelX, y), AutoSize = true };
            tbAddress = new TextBox() { Location = new Point(textX, y - 3), Width = 240 };
            y += dy + 10;

            chbInternet = new CheckBox()
            {
                Text = "Підключено інтернет",
                Location = new Point(labelX, y),
                AutoSize = true
            };
            y += dy;

            chbInternational = new CheckBox()
            {
                Text = "Міжнародний зв'язок",
                Location = new Point(labelX, y),
                AutoSize = true
            };
            y += dy + 10;

            btnOk = new Button() { Text = "OK", Location = new Point(140, y), Width = 80 };
            btnCancel = new Button() { Text = "Скасувати", Location = new Point(230, y), Width = 100 };

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[]
            {
                lblFullName, tbFullName,
                lblPhone, tbPhone,
                lblOperator, tbOperator,
                lblTariff, tbTariff,
                lblMinutes, tbMinutes,
                lblFee, tbFee,
                lblAddress, tbAddress,
                chbInternet, chbInternational,
                btnOk, btnCancel
            });
        }

        private void LoadDataFromSubscriber()
        {
            if (TheSubscriber == null) return;

            tbFullName.Text = TheSubscriber.FullName;
            tbPhone.Text = TheSubscriber.PhoneNumber;
            tbOperator.Text = TheSubscriber.Operator;
            tbTariff.Text = TheSubscriber.Tariff;
            if (TheSubscriber.CallMinutesPerMonth > 0)
                tbMinutes.Text = TheSubscriber.CallMinutesPerMonth.ToString();
            if (TheSubscriber.MonthlyFee > 0)
                tbFee.Text = TheSubscriber.MonthlyFee.ToString("0.00");
            tbAddress.Text = TheSubscriber.Address;
            chbInternet.Checked = TheSubscriber.HasInternet;
            chbInternational.Checked = TheSubscriber.HasInternationalCalls;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            try
            {
                TheSubscriber.FullName = tbFullName.Text;
                TheSubscriber.PhoneNumber = tbPhone.Text;
                TheSubscriber.Operator = tbOperator.Text;
                TheSubscriber.Tariff = tbTariff.Text;
                TheSubscriber.Address = tbAddress.Text;

                TheSubscriber.CallMinutesPerMonth = int.Parse(tbMinutes.Text);
                TheSubscriber.MonthlyFee = double.Parse(tbFee.Text);

                TheSubscriber.HasInternet = chbInternet.Checked;
                TheSubscriber.HasInternationalCalls = chbInternational.Checked;

                this.DialogResult = DialogResult.OK;
            }
            catch
            {
                MessageBox.Show(
                    "Перевірте коректність числових полів (хвилини, абонплата).",
                    "Помилка введення",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
