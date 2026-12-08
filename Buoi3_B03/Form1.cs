namespace Buoi3_B03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Vui lòng nhập FirstName!", "Thông báo");
                txtFirstName.Focus();
                return;
            }

            ListViewItem item = new ListViewItem(txtFirstName.Text.Trim());
            item.SubItems.Add(txtLastName.Text.Trim());
            item.SubItems.Add(txtPhone.Text.Trim());

            lvSinhVien.Items.Add(item);

            XoaTrangONhap();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (lvSinhVien.SelectedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn một dòng cần sửa!", "Thông báo");
                return;
            }

            ListViewItem selected = lvSinhVien.SelectedItems[0];
            selected.SubItems[0].Text = txtFirstName.Text.Trim();
            selected.SubItems[1].Text = txtLastName.Text.Trim();
            selected.SubItems[2].Text = txtPhone.Text.Trim();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lvSinhVien.SelectedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn một dòng cần xóa!", "Thông báo");
                return;
            }

            lvSinhVien.Items.Remove(lvSinhVien.SelectedItems[0]);
            XoaTrangONhap();
        }

        private void XoaTrangONhap()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhone.Clear();
            txtFirstName.Focus();
        }

        private void lvSinhVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvSinhVien.SelectedItems.Count > 0)
            {
                ListViewItem selected = lvSinhVien.SelectedItems[0];
                txtFirstName.Text = selected.SubItems[0].Text;
                txtLastName.Text = selected.SubItems.Count > 1 ? selected.SubItems[1].Text : "";
                txtPhone.Text = selected.SubItems.Count > 2 ? selected.SubItems[2].Text : "";
            }
        }
    }
}
