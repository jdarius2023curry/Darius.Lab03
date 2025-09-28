namespace Darius.Lab03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblDemoLabel_Click(object sender, EventArgs e)
        {
            lblDemoLabel.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            lblDemoLabel.Top = 5;
            lblDemoLabel.Left = 550;
            this.Height = 150;
            this.Width = 750;
            lblDemoLabel.ForeColor = System.Drawing.Color.Yellow;
            lblDemoLabel.BackColor = System.Drawing.Color.Navy;
            lblDemoLabel.Width = 125;
            lblDemoLabel.Height = 50;
            lblDemoLabel.Text = "123456789";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblDemoLabel.Text = "0";
        }

        private void txtDemotextBox_TextChanged(object sender, EventArgs e)
        {
            txtDemotextBox.TextAlign = HorizontalAlignment.Right;
        }

        private void btnDemobutton1_Click(object sender, EventArgs e)
        {
            chkDemo1.CheckAlign = ContentAlignment.TopLeft;
            chkDemo2.CheckAlign = ContentAlignment.MiddleCenter;
            chkDemo3.CheckAlign = ContentAlignment.BottomRight;
            lblDemoLabel.Visible = false;
        }

        private void btnDemobutton2_Click(object sender, EventArgs e)
        {
            txtDemotextBox.Text = chkDemo1.Checked.ToString();
            chkDemo1.Checked= true;
            lblDemoLabel.Visible = true;
        }
    }
}
