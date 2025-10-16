using System.Text.RegularExpressions;

namespace RegularExpression
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string inputText = textBox1.Text;
            string[] words = inputText.Split(' ', '\n', '\r', '\t'); 
            Regex regex = new Regex(@"^[0-9]+(\.[0-9]+)?[eE][+-]?[0-9]+$");

            textBox2.Clear();
            bool found = false;

            foreach (string word in words)
            {
                if (regex.IsMatch(word))
                {
                    textBox2.AppendText(word);
                    found = true;
                }
            }

            if (!found)
            {
                MessageBox.Show("No valid scientific notation numbers found.");
            }
        }
    }
}
