using System;
using System.Windows.Forms;

namespace project01
{
    public partial class Form1 : Form
    {
        Movie mov1 = new Movie("Ballet Shoes", "Drama", 7);
        Movie mov2 = new Movie("Be with You", "Romance", 10);
        Movie mov3 = new Movie("ABCD", "Musical", 10);

        User user = new User("Tasnim");

        public Form1()
        {
            InitializeComponent();

            comboBox1.Items.Add(mov1);
            comboBox1.Items.Add(mov2);
            comboBox1.Items.Add(mov3);

            btnWatch.Click += btnWatch_Click;
            btnRate.Click += btnRate_Click;
        }

        private void btnWatch_Click(object sender, EventArgs e)
        {
            Movie selected = comboBox1.SelectedItem as Movie;
            if (selected == null) return;

            string result = user.WatchMovie(selected);
            listBox1.Items.Add(result);
        }

        private void btnRate_Click(object sender, EventArgs e)
        {
            Movie selected = comboBox1.SelectedItem as Movie;
            if (selected == null) return;

            if (!int.TryParse(txtRate.Text, out int rate))
            {
                MessageBox.Show("Enter number!");
                return;
            }

            string result = user.RateMovie(selected, rate);
            listBox1.Items.Add(result);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}