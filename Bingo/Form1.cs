using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bingo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void play_Click(object sender, EventArgs e)
        {
            Form1 main = new Form1();
            Form2 game = new Form2();
            main.Close();
            game.Show();
        }

        private void exit_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show("Are you sure you want to Exit?", "Wag po plss :(", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void guide_Click(object sender, EventArgs e)
        {
            Form4 guide = new Form4();
            guide.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
