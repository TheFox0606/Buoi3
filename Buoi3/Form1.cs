namespace Buoi3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox2.Text = textBox1.Text;
            textBox1.Text = "";
        }

        private void frm1_Load(object sender, EventArgs e)
        {
            this.Text = "sau khi load";
            this.BackColor = Color.Black;
        }
        private void Form1_Click(object sender, EventArgs e)
        {
            this.Text = "sau khi click";
            this.BackColor = Color.Red;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
           DialogResult result = MessageBox.Show("bạn có muốn thoát không?", "xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        }
    }
}