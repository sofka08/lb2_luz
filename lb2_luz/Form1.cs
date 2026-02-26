using System;
using System.Windows.Forms;

namespace lb2_luz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // кнопка вычисления
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                int[] numbers = new int[10];

                // собираем данные из полей
                numbers[0] = int.Parse(txtElement1.Text);
                numbers[1] = int.Parse(txtElement2.Text);
                numbers[2] = int.Parse(txtElement3.Text);
                numbers[3] = int.Parse(txtElement4.Text);
                numbers[4] = int.Parse(txtElement5.Text);
                numbers[5] = int.Parse(txtElement6.Text);
                numbers[6] = int.Parse(txtElement7.Text);
                numbers[7] = int.Parse(txtElement8.Text);
                numbers[8] = int.Parse(txtElement9.Text);
                numbers[9] = int.Parse(txtElement10.Text);

                int sum = 0;
                foreach (int n in numbers) sum += n;

                lblResult.Text = "Сумма: " + sum.ToString();
            }
            catch
            {
                MessageBox.Show("Введите числа во все поля!");
            }
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                this.SelectNextControl((Control)sender, true, true, true, true);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Up)
            {
                this.SelectNextControl((Control)sender, false, true, true, true);
                e.Handled = true;
            }
        }
    }
}
