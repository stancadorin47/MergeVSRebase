namespace MergeVsRebase
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Button Master was pressed");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Button Feature A1 was pressed");
        }

        private void btnFeatureA2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Button Feature A2 was pressed");
        }
    }
}
