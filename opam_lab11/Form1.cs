using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace opam_lab11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            button1.Click += button1_Click;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                label1.Text = "Оберіть рядок у ListBox";
                return;
            }

            string text = listBox1.SelectedItem.ToString();

            StringBuilder digits = new StringBuilder();

            foreach (char c in text)
            {
                if (char.IsDigit(c))
                {
                    digits.Append(c);
                }
            }

            label1.Text = digits.Length > 0
                ? $"Цифри: {digits}"
                : "У рядку немає цифр";
        }

    }
}
