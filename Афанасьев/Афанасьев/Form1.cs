using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Афанасьев
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            listBox1.Items.Add("Дюймы    |    Сантиметры");
            listBox1.Items.Add("-------------------------");

            for (int i = 1; i <= 20; i++)
            {
                double cm = i * 2.5;
                listBox1.Items.Add($"{i, 3} дюйм = {cm,6:F2} см");
            }
        }
    }
}
