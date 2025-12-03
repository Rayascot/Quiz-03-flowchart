namespace Quiz_03_flowchart
{
    public partial class Form1 : Form
    {
        int bonk;
        int score =10;
        string capital;

        public Form1()
        {
            InitializeComponent();
        }

        private void bonkButton_Click(object sender, EventArgs e)
        {
            bonk += 1;
            if (bonk == 1)
            {
                OutputLabel.Text = "What is the capital of Canada?";
                inputAnwser.Visible = true;
            }
            else if (bonk >1)
            {
                capital = Convert.ToString(inputAnwser.Text);
                if (capital == "Ottawa")
                {
                    score = score +5;
                    scoreOutput.Text = $"Score: {score}";
                }
                else
                { score = score -5;
                    scoreOutput.Text = $"Score: {score}";
                }
            }
             
        }
    }
}
