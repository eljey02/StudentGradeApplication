using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentGradeApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string studentName;
            double englishGrade, mathGrade, scienceGrade, filipinoGrade, historyGrade;
            double averageGrade;
            string status;

            studentName = textBox1.Text;
            englishGrade = double.Parse(textBox2.Text);
            mathGrade = double.Parse(textBox3.Text);
            scienceGrade = double.Parse(textBox4.Text);
            filipinoGrade = double.Parse(textBox5.Text);
            historyGrade = double.Parse(textBox6.Text);

            averageGrade = (englishGrade + mathGrade + scienceGrade + filipinoGrade + historyGrade) / 5;

            status = (averageGrade >= 75) ? "The student passed." : "The student failed.";

            label9.Text = $"{status}\nThe General Average of\n {studentName} is {averageGrade:F2}.";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
