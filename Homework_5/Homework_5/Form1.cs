namespace Homework_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dictionary<string, int> elements = new Dictionary<string, int>();
            foreach (Control control in this.Controls)
            {
                string type = control.GetType().Name;
                if (elements.ContainsKey(type))
                {
                    elements[type]++;
                }
                else
                {
                    elements[type] = 1;
                }
            }

            int total = this.Controls.Count;
            string message = "Кількість елементів на формі: " + total + "\n";
            foreach (var item in elements)
            {
                message += item.Key + ": " + item.Value + "\n";
            }
            MessageBox.Show(message);
        }
    }
}
