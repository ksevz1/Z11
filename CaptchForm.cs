using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Z11
{
    public partial class CaptchForm : Form
    {
        private string Captcha;

        public CaptchForm()
        {
            InitializeComponent();
        }

        private void CaptchForm_Load(object sender, EventArgs e)
        {
            CreateCaptcha();
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            CreateCaptcha();
        }

        private void textBoxCaptcha_TextChanged(object sender, EventArgs e)
        {
            if (textBoxCaptcha.Text == Captcha) Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            CreateCaptcha();
        }

        private void CreateCaptcha()
        {
            timer1.Stop();
            string combination = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            Captcha = String.Empty;
            Random r = new Random();
            for (int i = 0; i < 5; i++)
            {
                Captcha += combination[r.Next() % combination.Length];
            }
            labelCaptcha.Text = Captcha;
            timer1.Start();
        }
    }
}
