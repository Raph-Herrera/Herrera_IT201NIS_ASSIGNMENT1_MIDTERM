using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Herrera_IT201NIS_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double[] cpScorespre = {
                double.Parse(ass1prescore.Text),
                double.Parse(ass2prescore.Text),
                double.Parse(seat1prescore.Text),
                double.Parse(seat2prescore.Text),
                double.Parse(rec1prescore.Text),
                double.Parse(rec2prescore.Text)
                };

                double[] cpTotalspre = {
                double.Parse(ass1pretotal.Text),
                double.Parse(ass2pretotal.Text),
                double.Parse(seat1pretotal.Text),
                double.Parse(seat2pretotal.Text),
                double.Parse(rec1pretotal.Text),
                double.Parse(rec2pretotal.Text)
                };

                double[] labScorespre = {
                double.Parse(lab1prescore.Text),
                double.Parse(lab2prescore.Text),
                double.Parse(lab3prescore.Text),
                double.Parse(lab4prescore.Text),
                };

                double[] labTotalspre = {
                double.Parse(lab1pretotal.Text),
                double.Parse(lab2pretotal.Text),
                double.Parse(lab3pretotal.Text),
                double.Parse(lab4pretotal.Text),
                };

                double[] quizScorespre = {
                double.Parse(quiz1prescore.Text),
                double.Parse(quiz2prescore.Text),
                double.Parse(quiz3prescore.Text),
                };

                double[] quizTotalspre = {
                double.Parse(quiz1pretotal.Text),
                double.Parse(quiz2pretotal.Text),
                double.Parse(quiz3pretotal.Text),
                };

                double[] labexamScorespre = {
                double.Parse(labex1prescore.Text),
                double.Parse(labex2prescore.Text),
                };

                double[] labexamTotalspre = {
                double.Parse(labex1pretotal.Text),
                double.Parse(labex2pretotal.Text),
                };

                double prelimexamscore1 = double.Parse(prelimexamscore.Text);
                double prelimexamtotal1 = double.Parse(prelimexamtotal.Text);

                double cpPercentageSumpre = 0;
                double labPercentageSumpre = 0;
                double quizPercentageSumpre = 0;
                double labexamPercentageSumpre = 0;

                for (int i = 0; i < cpScorespre.Length; i++)
                {
                    if (cpTotalspre[i] == 0)
                    {
                        MessageBox.Show("Total score cannot be zero.");
                        return;
                    }

                    if (cpScorespre[i] > cpTotalspre[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }

                    if (cpScorespre[i] < 0 || cpTotalspre[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    double currentPercentage = (cpScorespre[i] / cpTotalspre[i]) * 60 + 40;
                    cpPercentageSumpre += currentPercentage;
                }
                double classPerformanceAveragepre = cpPercentageSumpre / cpScorespre.Length;
                cpAVGpre.Text = classPerformanceAveragepre.ToString("0.00");

                for (int i = 0; i < labScorespre.Length; i++)
                {
                    if (labTotalspre[i] == 0)
                    {
                        MessageBox.Show("Total score cannot be zero.");
                        return;
                    }

                    if (labScorespre[i] > labTotalspre[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }

                    if (labScorespre[i] < 0 || labTotalspre[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    double currentPercentage = (labScorespre[i] / labTotalspre[i]) * 60 + 40;
                    labPercentageSumpre += currentPercentage;
                }
                double labExerciseAveragepre = labPercentageSumpre / labScorespre.Length;
                labAVGpre.Text = labExerciseAveragepre.ToString("0.00");

                for (int i = 0; i < quizScorespre.Length; i++)
                {
                    if (quizTotalspre[i] == 0)
                    {
                        MessageBox.Show("Total score cannot be zero.");
                        return;
                    }

                    if (quizScorespre[i] > quizTotalspre[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }

                    if (quizScorespre[i] < 0 || quizTotalspre[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    double currentPercentage = (quizScorespre[i] / quizTotalspre[i]) * 60 + 40;
                    quizPercentageSumpre += currentPercentage;
                }
                double quizzesAveragepre = quizPercentageSumpre / quizScorespre.Length;
                quizAVGpre.Text = quizzesAveragepre.ToString("0.00");

                for (int i = 0; i < labexamScorespre.Length; i++)
                {
                    if (labexamTotalspre[i] == 0)
                    {
                        MessageBox.Show("Total score cannot be zero.");
                        return;
                    }

                    if (labexamScorespre[i] > labexamTotalspre[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }

                    if (labexamScorespre[i] < 0 || labexamTotalspre[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    double currentPercentage = (labexamScorespre[i] / labexamTotalspre[i]) * 60 + 40;
                    labexamPercentageSumpre += currentPercentage;
                }
                double labexamAveragepre = labexamPercentageSumpre / labexamScorespre.Length;
                labexamAVGpre.Text = labexamAveragepre.ToString("0.00");


                if (prelimexamtotal1 == 0)
                {
                    MessageBox.Show("Total score cannot be zero.");
                    return;
                }

                if (prelimexamscore1 > prelimexamtotal1)
                {
                    MessageBox.Show("Score cannot be greater than Total.");
                    return;
                }

                if (prelimexamscore1 < 0 || prelimexamtotal1 < 0)
                {
                    MessageBox.Show("Values must not be negative.");
                    return;
                }
                double examAveragepre = (prelimexamscore1 / prelimexamtotal1) * 60 + 40;
                examAVGpre.Text = examAveragepre.ToString("0.00");
                double prelims =
                    (classPerformanceAveragepre * 0.10) +
                    (labExerciseAveragepre * 0.10) +
                    (quizzesAveragepre * 0.20) +
                    (labexamAveragepre * 0.20) +
                    (examAveragepre * 0.40);
                prelimaverage.Text = prelims.ToString("0.00");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers in all prelim fields.");
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void ClearAllTextBoxes(Control control)
        {
            foreach (Control c in control.Controls)
            {
                if (c is TextBox)
                {
                    ((TextBox)c).Clear();
                }
                else if (c.HasChildren)
                {
                    ClearAllTextBoxes(c);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAllTextBoxes(this);
        }



        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMidterms_Click(object sender, EventArgs e)
        {
            try
            {
                double[] cpScoresmid = {
                double.Parse(ass1midscore.Text),
                double.Parse(ass2midscore.Text),
                double.Parse(seat1midscore.Text),
                double.Parse(seat2midscore.Text),
                double.Parse(rec1midscore.Text),
                double.Parse(rec2midscore.Text)
                };

                double[] cpTotalsmid = {
                double.Parse(ass1midtotal.Text),
                double.Parse(ass2midtotal.Text),
                double.Parse(seat1midtotal.Text),
                double.Parse(seat2midtotal.Text),
                double.Parse(rec1midtotal.Text),
                double.Parse(rec2midtotal.Text)
                };

                double[] labScoresmid = {
                double.Parse(lab1midscore.Text),
                double.Parse(lab2midscore.Text),
                double.Parse(lab3midscore.Text),
                double.Parse(lab4midscore.Text),
                };

                double[] labTotalsmid = {
                double.Parse(lab1midtotal.Text),
                double.Parse(lab2midtotal.Text),
                double.Parse(lab3midtotal.Text),
                double.Parse(lab4midtotal.Text),
                };

                double[] quizScoresmid = {
                double.Parse(quiz1midscore.Text),
                double.Parse(quiz2midscore.Text),
                double.Parse(quiz3midscore.Text),
                };

                double[] quizTotalsmid = {
                double.Parse(quiz1midtotal.Text),
                double.Parse(quiz2midtotal.Text),
                double.Parse(quiz3midtotal.Text),
                };

                double[] labexamScoresmid = {
                double.Parse(labex1midscore.Text),
                double.Parse(labex2midscore.Text),
                };

                double[] labexamTotalsmid = {
                double.Parse(labex1midtotal.Text),
                double.Parse(labex2midtotal.Text),
                };

                double midtermexamscore1 = double.Parse(midtermexamscore.Text);
                double midtermexamtotal1 = double.Parse(midtermexamtotal.Text);

                double cpPercentageSummid = 0;
                double labPercentageSummid = 0;
                double quizPercentageSummid = 0;
                double labexamPercentageSummid = 0;

                for (int i = 0; i < cpScoresmid.Length; i++)
                {
                    if (cpTotalsmid[i] == 0)
                    {
                        MessageBox.Show("Total score cannot be zero.");
                        return;
                    }

                    if (cpScoresmid[i] > cpTotalsmid[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }

                    if (cpScoresmid[i] < 0 || cpTotalsmid[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    double currentPercentage = (cpScoresmid[i] / cpTotalsmid[i]) * 60 + 40;
                    cpPercentageSummid += currentPercentage;
                }
                double classPerformanceAveragemid = cpPercentageSummid / cpScoresmid.Length;
                cpAVGmid.Text = classPerformanceAveragemid.ToString("0.00");

                for (int i = 0; i < labScoresmid.Length; i++)
                {
                    if (labTotalsmid[i] == 0)
                    {
                        MessageBox.Show("Total score cannot be zero.");
                        return;
                    }

                    if (labScoresmid[i] > labTotalsmid[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }

                    if (labScoresmid[i] < 0 || labTotalsmid[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    double currentPercentage = (labScoresmid[i] / labTotalsmid[i]) * 60 + 40;
                    labPercentageSummid += currentPercentage;
                }
                double labExerciseAveragemid = labPercentageSummid / labScoresmid.Length;
                labAVGmid.Text = labExerciseAveragemid.ToString("0.00");

                for (int i = 0; i < quizScoresmid.Length; i++)
                {
                    if (quizTotalsmid[i] == 0)
                    {
                        MessageBox.Show("Total score cannot be zero.");
                        return;
                    }

                    if (quizScoresmid[i] > quizTotalsmid[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }

                    if (quizScoresmid[i] < 0 || quizTotalsmid[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    double currentPercentage = (quizScoresmid[i] / quizTotalsmid[i]) * 60 + 40;
                    quizPercentageSummid += currentPercentage;
                }
                double quizzesAveragemid = quizPercentageSummid / quizScoresmid.Length;
                quizAVGmid.Text = quizzesAveragemid.ToString("0.00");

                for (int i = 0; i < labexamScoresmid.Length; i++)
                {
                    if (labexamTotalsmid[i] == 0)
                    {
                        MessageBox.Show("Total score cannot be zero.");
                        return;
                    }

                    if (labexamScoresmid[i] > labexamTotalsmid[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }

                    if (labexamScoresmid[i] < 0 || labexamTotalsmid[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    double currentPercentage = (labexamScoresmid[i] / labexamTotalsmid[i]) * 60 + 40;
                    labexamPercentageSummid += currentPercentage;
                }
                double labexamAveragemid = labexamPercentageSummid / labexamScoresmid.Length;
                labexamAVGmid.Text = labexamAveragemid.ToString("0.00");


                if (midtermexamtotal1 == 0)
                {
                    MessageBox.Show("Total score cannot be zero.");
                    return;
                }

                if (midtermexamscore1 > midtermexamtotal1)
                {
                    MessageBox.Show("Score cannot be greater than Total.");
                    return;
                }

                if (midtermexamscore1 < 0 || midtermexamtotal1 < 0)
                {
                    MessageBox.Show("Values must not be negative.");
                    return;
                }
                double examAveragemid = (midtermexamscore1 / midtermexamtotal1) * 60 + 40;
                examAVGmid.Text = examAveragemid.ToString("0.00");
                double midterms =
                    (classPerformanceAveragemid * 0.10) +
                    (labExerciseAveragemid * 0.10) +
                    (quizzesAveragemid * 0.20) +
                    (labexamAveragemid * 0.20) +
                    (examAveragemid * 0.40);
                midtermaverage.Text = midterms.ToString("0.00");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers in all midterm fields.");
            }

        }

        private void btnFinals_Click(object sender, EventArgs e)
        {
            try
            {
                double[] cpScoresfinal = {
                double.Parse(ass1finalscore.Text),
                double.Parse(ass2finalscore.Text),
                double.Parse(seat1finalscore.Text),
                double.Parse(seat2finalscore.Text),
                double.Parse(rec1finalscore.Text),
                double.Parse(rec2finalscore.Text)
                };

                double[] cpTotalsfinal = {
                double.Parse(ass1finaltotal.Text),
                double.Parse(ass2finaltotal.Text),
                double.Parse(seat1finaltotal.Text),
                double.Parse(seat2finaltotal.Text),
                double.Parse(rec1finaltotal.Text),
                double.Parse(rec2finaltotal.Text)
                };

                double[] labScoresfinal = {
                double.Parse(lab1finalscore.Text),
                double.Parse(lab2finalscore.Text),
                double.Parse(lab3finalscore.Text),
                double.Parse(lab4finalscore.Text),
                };

                double[] labTotalsfinal = {
                double.Parse(lab1finaltotal.Text),
                double.Parse(lab2finaltotal.Text),
                double.Parse(lab3finaltotal.Text),
                double.Parse(lab4finaltotal.Text),
                };

                double[] quizScoresfinal = {
                double.Parse(quiz1finalscore.Text),
                double.Parse(quiz2finalscore.Text),
                double.Parse(quiz3finalscore.Text),
                };

                double[] quizTotalsfinal = {
                double.Parse(quiz1finaltotal.Text),
                double.Parse(quiz2finaltotal.Text),
                double.Parse(quiz3finaltotal.Text),
                };

                double presentationscore1 = double.Parse(presentationscore.Text);
                double presentationtotal1 = double.Parse(presentationtotal.Text);

                double manuscriptscore1 = double.Parse(manuscriptscore.Text);
                double manuscripttotal1 = double.Parse(manuscripttotal.Text);

                double finalexamscore1 = double.Parse(finalexamscore.Text);
                double finalexamtotal1 = double.Parse(finalexamtotal.Text);

                double cpPercentageSumfinal = 0;
                double labPercentageSumfinal = 0;
                double quizPercentageSumfinal = 0;

                for (int i = 0; i < cpScoresfinal.Length; i++)
                {
                    if (cpTotalsfinal[i] == 0)
                    {
                        MessageBox.Show("Total score cannot be zero.");
                        return;
                    }

                    if (cpScoresfinal[i] > cpTotalsfinal[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }

                    if (cpScoresfinal[i] < 0 || cpTotalsfinal[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    double currentPercentage = (cpScoresfinal[i] / cpTotalsfinal[i]) * 60 + 40;
                    cpPercentageSumfinal += currentPercentage;
                }
                double classPerformanceAveragefinal = cpPercentageSumfinal / cpScoresfinal.Length;
                cpAVGfinals.Text = classPerformanceAveragefinal.ToString("0.00");

                for (int i = 0; i < labScoresfinal.Length; i++)
                {
                    if (labTotalsfinal[i] == 0)
                    {
                        MessageBox.Show("Total score cannot be zero.");
                        return;
                    }

                    if (labScoresfinal[i] > labTotalsfinal[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }

                    if (labScoresfinal[i] < 0 || labTotalsfinal[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    double currentPercentage = (labScoresfinal[i] / labTotalsfinal[i]) * 60 + 40;
                    labPercentageSumfinal += currentPercentage;
                }
                double labExerciseAveragefinal = labPercentageSumfinal / labScoresfinal.Length;
                labAVGfinals.Text = labExerciseAveragefinal.ToString("0.00");

                for (int i = 0; i < quizScoresfinal.Length; i++)
                {
                    if (quizTotalsfinal[i] == 0)
                    {
                        MessageBox.Show("Total score cannot be zero.");
                        return;
                    }

                    if (quizScoresfinal[i] > quizTotalsfinal[i])
                    {
                        MessageBox.Show("Score cannot be greater than Total.");
                        return;
                    }

                    if (quizScoresfinal[i] < 0 || quizTotalsfinal[i] < 0)
                    {
                        MessageBox.Show("Values must not be negative.");
                        return;
                    }
                    double currentPercentage = (quizScoresfinal[i] / quizTotalsfinal[i]) * 60 + 40;
                    quizPercentageSumfinal += currentPercentage;
                }
                double quizzesAveragefinal = quizPercentageSumfinal / quizScoresfinal.Length;
                quizAVGfinals.Text = quizzesAveragefinal.ToString("0.00");


                if (presentationtotal1 == 0)
                {
                    MessageBox.Show("Total score cannot be zero.");
                    return;
                }

                if (presentationscore1 > presentationtotal1)
                {
                    MessageBox.Show("Score cannot be greater than Total.");
                    return;
                }

                if (presentationscore1 < 0 || presentationtotal1 < 0)
                {
                    MessageBox.Show("Values must not be negative.");
                    return;
                }

                if (manuscripttotal1 == 0)
                {
                    MessageBox.Show("Total score cannot be zero.");
                    return;
                }

                if (manuscriptscore1 > manuscripttotal1)
                {
                    MessageBox.Show("Score cannot be greater than Total.");
                    return;
                }

                if (manuscriptscore1 < 0 || manuscripttotal1 < 0)
                {
                    MessageBox.Show("Values must not be negative.");
                    return;
                }

                double finalprojectPercentageSum =
                    ((presentationscore1 / presentationtotal1) * 60 + 40) +
                    ((manuscriptscore1 / manuscripttotal1) * 60 + 40);
                double finalProjectAverage = finalprojectPercentageSum / 2;
                finalprojectAVG.Text = finalProjectAverage.ToString("0.00");

                if (finalexamtotal1 == 0)
                {
                    MessageBox.Show("Total score cannot be zero.");
                    return;
                }

                if (finalexamscore1 > finalexamtotal1)
                {
                    MessageBox.Show("Score cannot be greater than Total.");
                    return;
                }

                if (finalexamscore1 < 0 || finalexamtotal1 < 0)
                {
                    MessageBox.Show("Values must not be negative.");
                    return;
                }
                double examAveragefinal = (finalexamscore1 / finalexamtotal1) * 60 + 40;
                examAVGfinals.Text = examAveragefinal.ToString("0.00");
                double finals =
                    (classPerformanceAveragefinal * 0.10) +
                    (labExerciseAveragefinal * 0.10) +
                    (quizzesAveragefinal * 0.20) +
                    (finalProjectAverage * 0.20) +
                    (examAveragefinal * 0.40);
                finalsaverage.Text = finals.ToString("0.00");


            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers in all finals fields.");
            }

        }

        private void btnFinalGrade_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(prelimaverage.Text) ||
                string.IsNullOrWhiteSpace(midtermaverage.Text) ||
                string.IsNullOrWhiteSpace(finalsaverage.Text))
            {
                MessageBox.Show("Please have all averages before computing for final grade.");
                return;
            }
            else
            {
                double prelims = double.Parse(prelimaverage.Text);
                double midterms = double.Parse(midtermaverage.Text);
                double finals = double.Parse(finalsaverage.Text);
                double finalGrade =
                        (prelims * 0.33) +
                        (midterms * 0.33) +
                        (finals * 0.33);
                subjectaverage.Text = finalGrade.ToString("0.00");
            }
        }
    }
}