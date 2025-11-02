using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        double f(double x, ref int k1) 
        {
            switch (k1)
            {
                case 0: return x * x - 4;                     
                case 1: return 3 * x - 4 * Math.Log(x) - 5;    
                case 2: return x * x * x - 2 * x * x - 4;       
            }
            return 0;
        }

        double fp(double x, double d, ref int k1) 
        {
            return (f(x + d, ref k1) - f(x, ref k1)) / d;
        }

        double f2p(double x, double d, ref int k1) 
        {
            return (f(x + d, ref k1) + f(x - d, ref k1) - 2 * f(x, ref k1)) / (d * d);
        }

        void MDP(double a, double b, double Eps, ref int k1, ref int L, ref double root)
        {
            double c = 0, Fc;

            while (b - a > Eps)
            {
                c = 0.5 * (b - a) + a;
                L++; 
                Fc = f(c, ref k1);

                if (Math.Abs(Fc) < Eps) 
                {
                    root = c;
                    return;
                }

                if (f(a, ref k1) * Fc > 0)
                    a = c;
                else
                    b = c;
            }

            root = c;
        }

        void MN(double a, double b, double Eps, ref int k1, int Kmax, ref int L, ref double root)
        {
            double x, Dx, D;
            int i;

            Dx = 0.0;
            D = Eps / 100.0;
            x = b;

            if (f(x, ref k1) * f2p(x, D, ref k1) < 0)
                x = a;
            if (f(x, ref k1) * f2p(x, D, ref k1) < 0)
                MessageBox.Show("Для цього рівняння збіжність ітерацій не гарантована");

            for (i = 1; i <= Kmax; i++)
            {
                Dx = f(x, ref k1) / fp(x, D, ref k1);
                x = x - Dx;

                if (Math.Abs(Dx) < Eps)
                {
                    L = i;
                    root = x;
                    return;
                }
            }

            MessageBox.Show("За задану кількість ітерацій кореня не знайдено");
            root = -1000.0; 
        }

        int GetSelectedMethod()
        {
            if (rbMethodBisection.Checked) return 0;
            if (rbMethodNewton.Checked) return 1;
            return -1;
        }

        int GetSelectedEquation() 
        {
            if (rbEq0.Checked) return 0;
            if (rbEq0.Checked) return 1;
            if (rbEq2.Checked) return 2;
            return -1;
        }

        void UpdateKmaxVisibility()
        {
            bool isNewton = rbMethodNewton.Checked;
            label7.Visible = isNewton; 
            textBox4.Visible = isNewton;
            textBox4.Enabled = isNewton;
        }

        public Form1()
        {
            InitializeComponent();

            rbMethodBisection.CheckedChanged += (s, e) => UpdateKmaxVisibility();
            rbMethodNewton.CheckedChanged += (s, e) => UpdateKmaxVisibility();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateKmaxVisibility();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int L, k = -1, Kmax = 0, m = -1;
            double D, Eps = 0, a, b, root = 0;
            L = 0;

            m = GetSelectedMethod();
            if (m == -1)
            {
                MessageBox.Show("Оберіть метод!");
                return;
            }

            UpdateKmaxVisibility(); 

            k = GetSelectedEquation();
            if (k == -1)
            {
                MessageBox.Show("Оберіть рівняння!");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введіть число в textBox1");
                textBox1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Введіть число в textBox2");
                textBox2.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Введіть число в textBox3");
                textBox3.Focus();
                return;
            }

            a = Convert.ToDouble(textBox1.Text);
            b = Convert.ToDouble(textBox2.Text);
            Eps = Convert.ToDouble(textBox3.Text);

            if (a > b)
            {
                D = a; a = b; b = D;
                textBox1.Text = a.ToString();
                textBox2.Text = b.ToString();
            }

            if ((Eps > 1e-1) || (Eps <= 0))
            {
                Eps = 1e-4;
                textBox3.Text = Eps.ToString();
            }

            if (m == 0)
            {
                if ((f(a, ref k)) * (f(b, ref k)) > 0)
                {
                    MessageBox.Show("Введіть правильний інтервал [a, b]!");
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox1.Focus();
                    return;
                }

                if (Math.Abs(f(a, ref k)) < Eps)
                {
                    textBox5.Text = a.ToString();
                    textBox6.Text = L.ToString();
                    return;
                }

                if (Math.Abs(f(b, ref k)) < Eps)
                {
                    textBox5.Text = b.ToString();
                    textBox6.Text = L.ToString();
                    return;
                }
            }

            switch (m)
            {
                case 0:
                    MDP(a, b, Eps, ref k, ref L, ref root);
                    textBox5.Text = root.ToString();
                    textBox6.Text = L.ToString();
                    label10.Text = "К-ть поділів =";
                    break;

                case 1:
                    if (!rbMethodNewton.Checked)
                        break;

                    if (string.IsNullOrWhiteSpace(textBox4.Text))
                    {
                        MessageBox.Show("Введіть Kmax у textBox4");
                        textBox4.Focus();
                        return;
                    }

                    Kmax = Convert.ToInt32(textBox4.Text);
                    MN(a, b, Eps, ref k, Kmax, ref L, ref root);
                    textBox5.Text = root.ToString();
                    textBox6.Text = L.ToString();
                    label10.Text = "К-ть ітерац. =";
                    break;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();

            UpdateKmaxVisibility();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
