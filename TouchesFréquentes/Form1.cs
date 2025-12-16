namespace TouchesFréquentes
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                SendKeys.Send(button.Text);
                foreach (Control control in Controls)
                {
                    if (control.Text == shiftButton.Text)
                        continue;
                    control.Text = control.Text.ToLower();
                }
            }
        }

        private void ShiftButton_Click(object sender, EventArgs e)
        {
            foreach (Control control in Controls)
            {
                if (control.Text == shiftButton.Text)
                    continue;
                control.Text = control.Text.ToUpper();
            }
        }
    }
}
