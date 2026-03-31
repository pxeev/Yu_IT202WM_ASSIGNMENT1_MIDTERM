using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YU_IT202WM_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private double CalculateGPA(double finalGrade)
        {
            double gpa;
            if (finalGrade >= 97.5)
                gpa = 1.0;
            else if (finalGrade >= 94.5)
                gpa = 1.25;
            else if (finalGrade >= 91.5)
                gpa = 1.5;
            else if (finalGrade >= 88.5)
                gpa = 1.75;
            else if (finalGrade >= 85.0)
                gpa = 2.0;
            else if (finalGrade >= 82.5)
                gpa = 2.25;
            else if (finalGrade >= 80.0)
                gpa = 2.5;
            else if (finalGrade >= 77.5)
                gpa = 2.75;
            else if (finalGrade >= 75.0)
                gpa = 3.0;
            else
                gpa = 5.0;
            return gpa;
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            double pA1Score, pA1Item;
            double pA2Score, pA2Item;
            double pSW1Score, pSW1Item;
            double pSW2Score, pSW2Item;
            double pRec1Score, pRec1Item;
            double pRec2Score, pRec2Item;
            double pLabAct1Score, pLabAct1Item;
            double pLabAct2Score, pLabAct2Item;
            double pLabAct3Score, pLabAct3Item;
            double pLabAct4Score, pLabAct4Item;
            double pQuiz1Score, pQuiz1Item;
            double pQuiz2Score, pQuiz2Item;
            double pQuiz3Score, pQuiz3Item;
            double pLabPrac1Score, pLabPrac1Item;
            double pLabPrac2Score, pLabPrac2Item;
            double pExamScore, pExamItem;
            double mA1Score, mA1Item;
            double mA2Score, mA2Item;
            double mSW1Score, mSW1Item;
            double mSW2Score, mSW2Item;
            double mRec1Score, mRec1Item;
            double mRec2Score, mRec2Item;
            double mLabAct1Score, mLabAct1Item;
            double mLabAct2Score, mLabAct2Item;
            double mLabAct3Score, mLabAct3Item;
            double mLabAct4Score, mLabAct4Item;
            double mQuiz1Score, mQuiz1Item;
            double mQuiz2Score, mQuiz2Item;
            double mQuiz3Score, mQuiz3Item;
            double mLabPrac1Score, mLabPrac1Item;
            double mLabPrac2Score, mLabPrac2Item;
            double mExamScore, mExamItem;
            double fA1Score, fA1Item;
            double fA2Score, fA2Item;
            double fSW1Score, fSW1Item;
            double fSW2Score, fSW2Item;
            double fRec1Score, fRec1Item;
            double fRec2Score, fRec2Item;
            double fLabAct1Score, fLabAct1Item;
            double fLabAct2Score, fLabAct2Item;
            double fLabAct3Score, fLabAct3Item;
            double fLabAct4Score, fLabAct4Item;
            double fQuiz1Score, fQuiz1Item;
            double fQuiz2Score, fQuiz2Item;
            double fQuiz3Score, fQuiz3Item;
            double manuscriptScore, manuscriptItem;
            double presentationScore, presentationItem;
            double fExamScore, fExamItem;

            try
            {
                pA1Score = double.Parse(TXT_PA1Score.Text);
                pA1Item = double.Parse(TXT_PA1Item.Text);
                pA2Score = double.Parse(TXT_PA2Score.Text);
                pA2Item = double.Parse(TXT_PA2Item.Text);
                pSW1Score = double.Parse(TXT_PSW1Score.Text);
                pSW1Item = double.Parse(TXT_PSW1Item.Text);
                pSW2Score = double.Parse(TXT_PSW2Score.Text);
                pSW2Item = double.Parse(TXT_PSW2Item.Text);
                pRec1Score = double.Parse(TXT_PRec1Score.Text);
                pRec1Item = double.Parse(TXT_PRec1Item.Text);
                pRec2Score = double.Parse(TXT_PRec2Score.Text);
                pRec2Item = double.Parse(TXT_PRec2Item.Text);
                pLabAct1Score = double.Parse(TXT_PLabAct1Score.Text);
                pLabAct1Item = double.Parse(TXT_PLabAct1Item.Text);
                pLabAct2Score = double.Parse(TXT_PLabAct2Score.Text);
                pLabAct2Item = double.Parse(TXT_PLabAct2Item.Text);
                pLabAct3Score = double.Parse(TXT_PLabAct3Score.Text);
                pLabAct3Item = double.Parse(TXT_PLabAct3Item.Text);
                pLabAct4Score = double.Parse(TXT_PLabAct4Score.Text);
                pLabAct4Item = double.Parse(TXT_PLabAct4Item.Text);
                pQuiz1Score = double.Parse(TXT_PQuiz1Score.Text);
                pQuiz1Item = double.Parse(TXT_PQuiz1Item.Text);
                pQuiz2Score = double.Parse(TXT_PQuiz2Score.Text);
                pQuiz2Item = double.Parse(TXT_PQuiz2Item.Text);
                pQuiz3Score = double.Parse(TXT_PQuiz3Score.Text);
                pQuiz3Item = double.Parse(TXT_PQuiz3Item.Text);
                pLabPrac1Score = double.Parse(TXT_PLabPrac1Score.Text);
                pLabPrac1Item = double.Parse(TXT_PLabPrac1Item.Text);
                pLabPrac2Score = double.Parse(TXT_PLabPrac2Score.Text);
                pLabPrac2Item = double.Parse(TXT_PLabPrac2Item.Text);
                pExamScore = double.Parse(TXT_PExamScore.Text);
                pExamItem = double.Parse(TXT_PExamItem.Text);
                mA1Score = double.Parse(TXT_MA1Score.Text);
                mA1Item = double.Parse(TXT_MA1Item.Text);
                mA2Score = double.Parse(TXT_MA2Score.Text);
                mA2Item = double.Parse(TXT_MA2Item.Text);
                mSW1Score = double.Parse(TXT_MSW1Score.Text);
                mSW1Item = double.Parse(TXT_MSW1Item.Text);
                mSW2Score = double.Parse(TXT_MSW2Score.Text);
                mSW2Item = double.Parse(TXT_MSW2Item.Text);
                mRec1Score = double.Parse(TXT_MRec1Score.Text);
                mRec1Item = double.Parse(TXT_MRec1Item.Text);
                mRec2Score = double.Parse(TXT_Rec2Score.Text);
                mRec2Item = double.Parse(TXT_MRec2Item.Text);
                mLabAct1Score = double.Parse(TXT_MLabAct1Score.Text);
                mLabAct1Item = double.Parse(TXT_MLabAct1Item.Text);
                mLabAct2Score = double.Parse(TXT_MLabAct2Score.Text);
                mLabAct2Item = double.Parse(TXT_MLabAct2Item.Text);
                mLabAct3Score = double.Parse(TXT_MLabAct3Score.Text);
                mLabAct3Item = double.Parse(TXT_MLabAct3Item.Text);
                mLabAct4Score = double.Parse(TXT_MLabAct4Score.Text);
                mLabAct4Item = double.Parse(TXT_MLabAct4Item.Text);
                mQuiz1Score = double.Parse(TXT_MQuiz1Score.Text);
                mQuiz1Item = double.Parse(TXT_MQuiz1Item.Text);
                mQuiz2Score = double.Parse(TXT_MQuiz2Score.Text);
                mQuiz2Item = double.Parse(TXT_MQuiz2Item.Text);
                mQuiz3Score = double.Parse(TXT_MQuiz3Score.Text);
                mQuiz3Item = double.Parse(TXT_MQuiz3Item.Text);
                mLabPrac1Score = double.Parse(TXT_MLabPrac1Score.Text);
                mLabPrac1Item = double.Parse(TXT_MLabPrac1Item.Text);
                mLabPrac2Score = double.Parse(TXT_MLabPrac2Score.Text);
                mLabPrac2Item = double.Parse(TXT_MLabPrac2Item.Text);
                mExamScore = double.Parse(TXT_MExamScore.Text);
                mExamItem = double.Parse(TXT_MExamItem.Text);
                fA1Score = double.Parse(TXT_FA1Score.Text);
                fA1Item = double.Parse(TXT_FA1Item.Text);
                fA2Score = double.Parse(TXT_FA2Score.Text);
                fA2Item = double.Parse(TXT_FA2Item.Text);
                fSW1Score = double.Parse(TXT_FSW1Score.Text);
                fSW1Item = double.Parse(TXT_FSW1Item.Text);
                fSW2Score = double.Parse(TXT_FSW2Score.Text);
                fSW2Item = double.Parse(TXT_FSW2Item.Text);
                fRec1Score = double.Parse(TXT_FRec1Score.Text);
                fRec1Item = double.Parse(TXT_FRec1Item.Text);
                fRec2Score = double.Parse(TXT_FRec2Score.Text);
                fRec2Item = double.Parse(TXT_FRec2Item.Text);
                fLabAct1Score = double.Parse(TXT_FLabAct1Score.Text);
                fLabAct1Item = double.Parse(TXT_FLabAct1Item.Text);
                fLabAct2Score = double.Parse(TXT_FLabAct2Score.Text);
                fLabAct2Item = double.Parse(TXT_FLabAct2Item.Text);
                fLabAct3Score = double.Parse(TXT_FLabAct3Score.Text);
                fLabAct3Item = double.Parse(TXT_FLabAct3Item.Text);
                fLabAct4Score = double.Parse(TXT_FLabAct4Score.Text);
                fLabAct4Item = double.Parse(TXT_FLabAct4Item.Text);
                fQuiz1Score = double.Parse(TXT_FQuiz1Score.Text);
                fQuiz1Item = double.Parse(TXT_FQuiz1Item.Text);
                fQuiz2Score = double.Parse(TXT_FQuiz2Score.Text);
                fQuiz2Item = double.Parse(TXT_FQuiz2Item.Text);
                fQuiz3Score = double.Parse(TXT_FQuiz3Score.Text);
                fQuiz3Item = double.Parse(TXT_FQuiz3Item.Text);
                manuscriptScore = double.Parse(TXT_ManuScore.Text);
                manuscriptItem = double.Parse(TXT_ManuItem.Text);
                presentationScore = double.Parse(TXT_PresScore.Text);
                presentationItem = double.Parse(TXT_PresItem.Text);
                fExamScore = double.Parse(TXT_FExamScore.Text);
                fExamItem = double.Parse(TXT_FExamItem.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers in all fields.");
                return;
            }

            double[] scores = {
                pA1Score, pA2Score, pSW1Score, pSW2Score, pRec1Score, pRec2Score,
                pLabAct1Score, pLabAct2Score, pLabAct3Score, pLabAct4Score,
                pQuiz1Score, pQuiz2Score, pQuiz3Score,
                pLabPrac1Score, pLabPrac2Score,
                pExamScore,
                mA1Score, mA2Score, mSW1Score, mSW2Score, mRec1Score, mRec2Score,
                mLabAct1Score, mLabAct2Score, mLabAct3Score, mLabAct4Score,
                mQuiz1Score, mQuiz2Score, mQuiz3Score,
                mLabPrac1Score, mLabPrac2Score,
                mExamScore,
                fA1Score, fA2Score, fSW1Score, fSW2Score, fRec1Score, fRec2Score,
                fLabAct1Score, fLabAct2Score, fLabAct3Score, fLabAct4Score,
                fQuiz1Score, fQuiz2Score, fQuiz3Score,
                manuscriptScore, presentationScore,
                fExamScore
            };

            double[] totals = {
                pA1Item, pA2Item, pSW1Item, pSW2Item, pRec1Item, pRec2Item,
                pLabAct1Item, pLabAct2Item, pLabAct3Item, pLabAct4Item,
                pQuiz1Item, pQuiz2Item, pQuiz3Item,
                pLabPrac1Item, pLabPrac2Item,
                pExamItem,
                mA1Item, mA2Item, mSW1Item, mSW2Item, mRec1Item, mRec2Item,
                mLabAct1Item, mLabAct2Item, mLabAct3Item, mLabAct4Item,
                mQuiz1Item, mQuiz2Item, mQuiz3Item,
                mLabPrac1Item, mLabPrac2Item,
                mExamItem,
                fA1Item, fA2Item, fSW1Item, fSW2Item, fRec1Item, fRec2Item,
                fLabAct1Item, fLabAct2Item, fLabAct3Item, fLabAct4Item,
                fQuiz1Item, fQuiz2Item, fQuiz3Item,
                manuscriptItem, presentationItem,
                fExamItem
            };


            for (int i = 0; i < scores.Length; i++)
            {
                if (scores[i] < 0 || totals[i] < 0)
                {
                    MessageBox.Show("Values must not be negative.");
                    return;
                }
                else if (scores[i] > totals[i])
                {
                    MessageBox.Show("Score cannot be greater than Total.");
                    return;
                }
            }


            for (int i = 0; i < totals.Length; i++)
            {
                if (totals[i] == 0)
                {
                    MessageBox.Show("Total score cannot be zero.");
                    return;
                }
            }

            double pA1Percent = (pA1Score / pA1Item) * 60 + 40;
            double pA2Percent = (pA2Score / pA2Item) * 60 + 40;
            double pSW1Percent = (pSW1Score / pSW1Item) * 60 + 40;
            double pSW2Percent = (pSW2Score / pSW2Item) * 60 + 40;
            double pRec1Percent = (pRec1Score / pRec1Item) * 60 + 40;
            double pRec2Percent = (pRec2Score / pRec2Item) * 60 + 40;

            TXT_PA1Percent.Text = pA1Percent.ToString("F2");
            TXT_PA2Percent.Text = pA2Percent.ToString("F2");
            TXT_PSW1Percent.Text = pSW1Percent.ToString("F2");
            TXT_PSW2Percent.Text = pSW2Percent.ToString("F2");
            TXT_PRec1Percent.Text = pRec1Percent.ToString("F2");
            TXT_MA1Percent.Text = pRec2Percent.ToString("F2");

            double pClassPerformance = (pA1Percent + pA2Percent + pSW1Percent + pSW2Percent + pRec1Percent + pRec2Percent) / 6;
            double pClassPerformanceEquivalent = (pClassPerformance / 100) * 10;
            TXT_PClassPartTotal.Text = pClassPerformanceEquivalent.ToString("F2");
 
            double pLabAct1Percent = (pLabAct1Score / pLabAct1Item) * 60 + 40;
            double pLabAct2Percent = (pLabAct2Score / pLabAct2Item) * 60 + 40;
            double pLabAct3Percent = (pLabAct3Score / pLabAct3Item) * 60 + 40;
            double pLabAct4Percent = (pLabAct4Score / pLabAct4Item) * 60 + 40;

            TXT_PLabAct1Percent.Text = pLabAct1Percent.ToString("F2");
            TXT_PLabAct2Percent.Text = pLabAct2Percent.ToString("F2");
            TXT_PLabAct3Percent.Text = pLabAct3Percent.ToString("F2");
            TXT_PLabAct4Percent.Text = pLabAct4Percent.ToString("F2");

            double pLabExercise = (pLabAct1Percent + pLabAct2Percent + pLabAct3Percent + pLabAct4Percent) / 4;
            double pLabExerciseEquivalent = (pLabExercise / 100) * 10;
            TXT_PLabExTotal.Text = pLabExerciseEquivalent.ToString("F2");

            double pQuiz1Percent = (pQuiz1Score / pQuiz1Item) * 60 + 40;
            double pQuiz2Percent = (pQuiz2Score / pQuiz2Item) * 60 + 40;
            double pQuiz3Percent = (pQuiz3Score / pQuiz3Item) * 60 + 40;

            TXT_PQuiz1Percent.Text = pQuiz1Percent.ToString("F2");
            TXT_PQuiz2Percent.Text = pQuiz2Percent.ToString("F2");
            TXT_PQuiz3Percent.Text = pQuiz3Percent.ToString("F2");

            double pQuizzes = (pQuiz1Percent + pQuiz2Percent + pQuiz3Percent) / 3;
            double pQuizzesEquivalent = (pQuizzes / 100) * 20;
            TXT_PQuizTotal.Text = pQuizzesEquivalent.ToString("F2");
 
            double pLabPrac1Percent = (pLabPrac1Score / pLabPrac1Item) * 60 + 40;
            double pLabPrac2Percent = (pLabPrac2Score / pLabPrac2Item) * 60 + 40;

            TXT_PLabPrac1Percent.Text = pLabPrac1Percent.ToString("F2");
            TXT_PLabPrac2Percent.Text = pLabPrac2Percent.ToString("F2");

            double pLabExam = (pLabPrac1Percent + pLabPrac2Percent) / 2;
            double pLabExamEquivalent = (pLabExam / 100) * 20;
            TXT_PLabPracTotal.Text = pLabExamEquivalent.ToString("F2");
 
            double pExamPercent = (pExamScore / pExamItem) * 60 + 40;
            TXT_PExamPercent.Text = pExamPercent.ToString("F2");
            double pExamEquivalent = (pExamPercent / 100) * 40;
            TXT_PExamTotal.Text = pExamEquivalent.ToString("F2");
 
            double prelimGrade = (pClassPerformance * 0.10) +
                                 (pLabExercise * 0.10) +
                                 (pQuizzes * 0.20) +
                                 (pLabExam * 0.20) +
                                 (pExamPercent * 0.40);

            LBL_PrelimGrade.Text = prelimGrade.ToString("F2");
            LBL_PrelimGPA.Text = CalculateGPA(prelimGrade).ToString("F2");
            if (prelimGrade < 75)
            {
                LBL_PrelimGrade.ForeColor = Color.Red;
                LBL_PrelimGPA.ForeColor = Color.Red;
            }
 
            double mA1Percent = (mA1Score / mA1Item) * 60 + 40;
            double mA2Percent = (mA2Score / mA2Item) * 60 + 40;
            double mSW1Percent = (mSW1Score / mSW1Item) * 60 + 40;
            double mSW2Percent = (mSW2Score / mSW2Item) * 60 + 40;
            double mRec1Percent = (mRec1Score / mRec1Item) * 60 + 40;
            double mRec2Percent = (mRec2Score / mRec2Item) * 60 + 40;

            TXT_MA1Percent.Text = mA1Percent.ToString("F2");
            TXT_MA2Percent.Text = mA2Percent.ToString("F2");
            TXT_MSW1Percent.Text = mSW1Percent.ToString("F2");
            TXT_MSW2Percent.Text = mSW2Percent.ToString("F2");
            TXT_MRec1Percent.Text = mRec1Percent.ToString("F2");
            TXT_MRec2Percent.Text = mRec2Percent.ToString("F2");

            double mClassPerformance = (mA1Percent + mA2Percent + mSW1Percent + mSW2Percent + mRec1Percent + mRec2Percent) / 6;
            double mClassPerformanceEquivalent = (mClassPerformance / 100) * 10;
            TXT_MClassPartTotal.Text = mClassPerformanceEquivalent.ToString("F2");

            double mLabAct1Percent = (mLabAct1Score / mLabAct1Item) * 60 + 40;
            double mLabAct2Percent = (mLabAct2Score / mLabAct2Item) * 60 + 40;
            double mLabAct3Percent = (mLabAct3Score / mLabAct3Item) * 60 + 40;
            double mLabAct4Percent = (mLabAct4Score / mLabAct4Item) * 60 + 40;

            TXT_PLabAct4Percent.Text = mLabAct1Percent.ToString("F2");
            TXT_MLabAct2Percent.Text = mLabAct2Percent.ToString("F2");
            TXT_MLabAct3Percent.Text = mLabAct3Percent.ToString("F2");
            TXT_MLabAct4Percent.Text = mLabAct4Percent.ToString("F2");

            double mLabExercise = (mLabAct1Percent + mLabAct2Percent + mLabAct3Percent + mLabAct4Percent) / 4;
            double mLabExerciseEquivalent = (mLabExercise / 100) * 10;
            TXT_MLabExTotal.Text = mLabExerciseEquivalent.ToString("F2");
 
            double mQuiz1Percent = (mQuiz1Score / mQuiz1Item) * 60 + 40;
            double mQuiz2Percent = (mQuiz2Score / mQuiz2Item) * 60 + 40;
            double mQuiz3Percent = (mQuiz3Score / mQuiz3Item) * 60 + 40;

            TXT_MQuiz1Percent.Text = mQuiz1Percent.ToString("F2");
            TXT_MQuiz2Percent.Text = mQuiz2Percent.ToString("F2");
            TXT_MQuiz3Percent.Text = mQuiz3Percent.ToString("F2");

            double mQuizzes = (mQuiz1Percent + mQuiz2Percent + mQuiz3Percent) / 3;
            double mQuizzesEquivalent = (mQuizzes / 100) * 20;
            TXT_MQuizTotal.Text = mQuizzesEquivalent.ToString("F2");
 
            double mLabPrac1Percent = (mLabPrac1Score / mLabPrac1Item) * 60 + 40;
            double mLabPrac2Percent = (mLabPrac2Score / mLabPrac2Item) * 60 + 40;

            TXT_MLabPrac1Percent.Text = mLabPrac1Percent.ToString("F2");
            TXT_MLabPrac2Percent.Text = mLabPrac2Percent.ToString("F2");

            double mLabExam = (mLabPrac1Percent + mLabPrac2Percent) / 2;
            double mLabExamEquivalent = (mLabExam / 100) * 20;
            TXT_MLabPracTotal.Text = mLabExamEquivalent.ToString("F2");

            double mExamPercent = (mExamScore / mExamItem) * 60 + 40;
            TXT_MExamPercent.Text = mExamPercent.ToString("F2");
            double mExamEquivalent = (mExamPercent / 100) * 40;
            TXT_MExamTotal.Text = mExamEquivalent.ToString("F2");
 
            double midtermGrade = (mClassPerformance * 0.10) +
                                  (mLabExercise * 0.10) +
                                  (mQuizzes * 0.20) +
                                  (mLabExam * 0.20) +
                                  (mExamPercent * 0.40);

            LBL_MidtermGrade.Text = midtermGrade.ToString("F2");
            LBL_MidtermGPA.Text = CalculateGPA(midtermGrade).ToString("F2");
            if (midtermGrade < 75)
            {
                LBL_MidtermGrade.ForeColor = Color.Red;
                LBL_MidtermGPA.ForeColor = Color.Red;
            }

            double fA1Percent = (fA1Score / fA1Item) * 60 + 40;
            double fA2Percent = (fA2Score / fA2Item) * 60 + 40;
            double fSW1Percent = (fSW1Score / fSW1Item) * 60 + 40;
            double fSW2Percent = (fSW2Score / fSW2Item) * 60 + 40;
            double fRec1Percent = (fRec1Score / fRec1Item) * 60 + 40;
            double fRec2Percent = (fRec2Score / fRec2Item) * 60 + 40;

            TXT_FA1Percent.Text = fA1Percent.ToString("F2");
            TXT_FA2Percent.Text = fA2Percent.ToString("F2");
            TXT_FSW1Percent.Text = fSW1Percent.ToString("F2");
            TXT_FSW2Percent.Text = fSW2Percent.ToString("F2");
            TXT_FRec1Percent.Text = fRec1Percent.ToString("F2");
            TXT_FRec2Percent.Text = fRec2Percent.ToString("F2");

            double fClassPerformance = (fA1Percent + fA2Percent + fSW1Percent + fSW2Percent + fRec1Percent + fRec2Percent) / 6;
            double fClassPerformanceEquivalent = (fClassPerformance / 100) * 5;
            TXT_FClassPartTotal.Text = fClassPerformanceEquivalent.ToString("F2");

            double fLabAct1Percent = (fLabAct1Score / fLabAct1Item) * 60 + 40;
            double fLabAct2Percent = (fLabAct2Score / fLabAct2Item) * 60 + 40;
            double fLabAct3Percent = (fLabAct3Score / fLabAct3Item) * 60 + 40;
            double fLabAct4Percent = (fLabAct4Score / fLabAct4Item) * 60 + 40;

            TXT_FLabAct1Percent.Text = fLabAct1Percent.ToString("F2");
            TXT_FLabAct2Percent.Text = fLabAct2Percent.ToString("F2");
            TXT_FLabAct3Percent.Text = fLabAct3Percent.ToString("F2");
            TXT_FLabAct4Percent.Text = fLabAct4Percent.ToString("F2");

            double fLabExercise = (fLabAct1Percent + fLabAct2Percent + fLabAct3Percent + fLabAct4Percent) / 4;
            double fLabExerciseEquivalent = (fLabExercise / 100) * 10;
            txtFLabExTotal.Text = fLabExerciseEquivalent.ToString("F2");

            double fQuiz1Percent = (fQuiz1Score / fQuiz1Item) * 60 + 40;
            double fQuiz2Percent = (fQuiz2Score / fQuiz2Item) * 60 + 40;
            double fQuiz3Percent = (fQuiz3Score / fQuiz3Item) * 60 + 40;

            TXT_FQuiz1Percent.Text = fQuiz1Percent.ToString("F2");
            TXT_FQuiz2Percent.Text = fQuiz2Percent.ToString("F2");
            TXT_FQuiz3Percent.Text = fQuiz3Percent.ToString("F2");

            double fQuizzes = (fQuiz1Percent + fQuiz2Percent + fQuiz3Percent) / 3;
            double fQuizzesEquivalent = (fQuizzes / 100) * 20;
            TXT_FQuizTotal.Text = fQuizzesEquivalent.ToString("F2");
 
            double manuscriptPercent = (manuscriptScore / manuscriptItem) * 60 + 40;
            double presentationPercent = (presentationScore / presentationItem) * 60 + 40;

            TXT_ManuPercent.Text = manuscriptPercent.ToString("F2");
            TXT_PresPercent.Text = presentationPercent.ToString("F2");

            double fFinalProject = (manuscriptPercent + presentationPercent) / 2;
            double fFinalProjectEquivalent = (fFinalProject / 100) * 25;
            TXT_ProjectTotal.Text = fFinalProjectEquivalent.ToString("F2");

            double fExamPercent = (fExamScore / fExamItem) * 60 + 40;
            TXT_FExamPercent.Text = fExamPercent.ToString("F2");
            double fExamEquivalent = (fExamPercent / 100) * 40;
            TXT_FExamTotal.Text = fExamEquivalent.ToString("F2");

            double finalsGrade = (fClassPerformance * 0.05) +
                                 (fLabExercise * 0.10) +
                                 (fQuizzes * 0.20) +
                                 (fFinalProject * 0.25) +
                                 (fExamPercent * 0.40);

            LBL_FinalsGrade.Text = finalsGrade.ToString("F2");
            LBL_FinalsGPA.Text = CalculateGPA(finalsGrade).ToString("F2");
            if (finalsGrade < 75)
            {
                LBL_FinalsGrade.ForeColor = Color.Red;
                LBL_FinalsGPA.ForeColor = Color.Red;
            }

            double finalGrade = (prelimGrade * 0.33) +
                                (midtermGrade * 0.33) +
                                (finalsGrade * 0.33);

            LBL_GWA.Text = finalGrade.ToString("F2");
            LBL_GPA.Text = CalculateGPA(finalGrade).ToString("F2");

            if (finalGrade >= 75)
            {
                LBL_Status.Text = "PASSED";
                LBL_Status.ForeColor = Color.Green;
            }
            else
            {
                LBL_Status.Text = "FAILED";
                LBL_GPA.ForeColor = Color.Red;
                LBL_Status.ForeColor = Color.Red;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in this.Controls)
            {
                ClearControls(ctrl);
            }

            LBL_GWA.Text = "____";
            LBL_Status.Text = "____";
            LBL_Status.ForeColor = Color.Black;
            LBL_MidtermGrade.Text = "____";
            LBL_MidtermGrade.ForeColor = Color.Black;
            LBL_FinalsGrade.Text = "____";
            LBL_FinalsGrade.ForeColor = Color.Black;
            LBL_PrelimGrade.Text = "____";
            LBL_PrelimGrade.ForeColor = Color.Black;
            LBL_GPA.Text = "____";
            LBL_GPA.ForeColor = Color.Black;
            LBL_PrelimGPA.Text = "____";
            LBL_PrelimGPA.ForeColor = Color.Black;
            LBL_MidtermGPA.Text = "____";
            LBL_MidtermGPA.ForeColor = Color.Black;
            LBL_FinalsGPA.Text = "____";
            LBL_FinalsGPA.ForeColor = Color.Black;
        }

        private void ClearControls(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox)
                    ((TextBox)ctrl).Clear();
                else if (ctrl.HasChildren)
                    ClearControls(ctrl);
            }
        }
    }
}
