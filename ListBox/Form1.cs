using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListBox
{
    public partial class ListBox : Form
    {
        public ListBox()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add(AddtoList.Text);
            AddtoList.Clear();
            AddtoList.Focus();
        }

        private void AddtoList_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int count = listBox1.Items.Count;
            MessageBox.Show("total items : " + count.ToString());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox1.Sorted = true;
        }

        //private void button4_Click(object sender, EventArgs e)
        //{
        //    listBox1.Items.Remove(listBox1.SelectedItem) ;
        //}

        private void button4_Click_1(object sender, EventArgs e)
        {
            listBox1.Items.RemoveAt(listBox1.SelectedIndex);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
        }

        private void ListBox_Load(object sender, EventArgs e)
        {
            AddtoList.Focus();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            listBox1.Sorted = true;
        }
    }
}
