using WinFormsApp1.classes;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        GetAnswer delegateAddition;
        DisplayOutput<string> displayOutput;
        private int num2;
        private int num1;

        public Form1()
        {
            InitializeComponent();
            delegateAddition = new GetAnswer(Formula.getSum);
            displayOutput = new DisplayOutput<string>(GenericDelegate.getMessage);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            

            if (string.IsNullOrEmpty($"{txtNum1.Text}") && string.IsNullOrEmpty($"{txtNum2.Text}"))
            {
                MessageBox.Show($"{delegateAddition(0, 0)}");
                return;
            }
            num1 = Int32.Parse(txtNum1.Text);
            num2 = Int32.Parse(txtNum2.Text);

            MessageBox.Show($"{delegateAddition(num1, num2)}");
        }
        
        private void btnMessage_Click(object sender, EventArgs e)
        {
            displayOutput = new DisplayOutput<string>(GenericDelegate.getMessage);
            MessageBox.Show(displayOutput("Success"));
        }
    }
}
