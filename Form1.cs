using EmployeesManagement.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeesManagement
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lvEmployees.Columns.Add("ID", 100);
            lvEmployees.Columns.Add("Name", 200);
            lvEmployees.Columns.Add("Email", 200);
            lvEmployees.Columns.Add("Phone", 200);
            lvEmployees.Columns.Add("B.Date", 200);
            cbGender.SelectedIndex = 0;
            cbView.SelectedIndex = 0;
            txtName.Focus();
        }


        bool IsIDUsed(string id)
        {

            foreach(ListViewItem Item in lvEmployees.Items)
            {
                if (Item.SubItems[0].Text == id) return true;
            }

            return false;
        }
        void ClearFields()
        {
            txtName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtBDate.Clear();
            txtID.Focus();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text) ||
                string.IsNullOrEmpty(txtName.Text) ||
                string.IsNullOrEmpty(txtEmail.Text) ||
                (!txtPhone.MaskCompleted) ||
                (!txtBDate.MaskCompleted))
                return;

            if (!IsIDUsed(txtID.Text))
            {
                ListViewItem Item = new ListViewItem(txtID.Text);
                Item.SubItems.Add(txtName.Text);
                Item.SubItems.Add(txtEmail.Text);
                Item.SubItems.Add(txtPhone.Text);
                Item.SubItems.Add(txtBDate.Text);
           

            Item.ImageIndex = cbGender.SelectedIndex;


            lvEmployees.Items.Add(Item);
             ClearFields();
            }
            else
            {
                MessageBox.Show("This ID {" + txtID.Text + "} is Used", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtID.Clear();
                txtID.Focus();
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if(lvEmployees.SelectedItems.Count == 0)
            {
                MessageBox.Show("No Selected Users To Remove", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                while(lvEmployees.SelectedItems.Count > 0)
                {
                    lvEmployees.Items.Remove(lvEmployees.SelectedItems[0]);
                }
            }
        }

        private void btnFillRandom_Click(object sender, EventArgs e)
        {
            for(byte i = 1; i <= 10; i++)
            {
                ListViewItem Item = new ListViewItem(i.ToString());
                Item.SubItems.Add("Employee" + i);
                Item.SubItems.Add("Employee" + i + "@gmail.com");
                Item.SubItems.Add("+963920012" + (500 + i).ToString());
                Item.SubItems.Add("0"+i+ "/01/2000");
                if (i % 2 == 0)
                    Item.ImageIndex = 0;
                else
                    Item.ImageIndex = 1;
                lvEmployees.Items.Add(Item);
            }
        }

        private void lvEmployees_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (string.IsNullOrEmpty(lvEmployees.SelectedItems[0].Text)) return;
           
            lblId.Text = lvEmployees.SelectedItems[0].SubItems[0].Text;
            lblName.Text = lvEmployees.SelectedItems[0].SubItems[1].Text;
            lblEmail.Text = lvEmployees.SelectedItems[0].SubItems[2].Text;
            lblUserPhone.Text = lvEmployees.SelectedItems[0].SubItems[3].Text;
            lblUserBDate.Text = lvEmployees.SelectedItems[0].SubItems[4].Text;
            if (lvEmployees.SelectedItems[0].ImageIndex == 0)
            {
                pictureBox1.Image = Resources.Boy;
            }
            else
                pictureBox1.Image = Resources.Girl;
        }

        private void cbView_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbView.SelectedIndex)
            {
                case 0:
                    lvEmployees.View = View.Details;
                    break;
                case 1:
                    lvEmployees.View = View.LargeIcon;
                    break;
                case 2:
                    lvEmployees.View = View.SmallIcon;
                    break;
                case 3:
                    lvEmployees.View = View.List;
                    break;
                case 4:
                    lvEmployees.View = View.Tile;
                    break;

                default:
                    lvEmployees.View = View.Details;
                    break;
            }
        }
    }
}
