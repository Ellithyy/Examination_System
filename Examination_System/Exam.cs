using System;
using System.Collections.Generic;

namespace Examination_System
{
    public abstract class Exam : ICloneable, IComparable<Exam>
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public List<Question> Questions { get; set; }

        protected Exam(int time, int numberOfQuestions)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            Questions = new List<Question>();
        }

        public abstract void ShowExam();

        public object Clone()
        {
            var clonedExam = (Exam)this.MemberwiseClone();
            clonedExam.Questions = new List<Question>(Questions);
            return clonedExam;
        }

        public int CompareTo(Exam other)
        {
            return Time.CompareTo(other.Time);
        }

        public override string ToString()
        {
            return $"Exam Time: {Time} min, Questions: {NumberOfQuestions}";
        }
    }

    public class FinalExam : Exam
    {
        public FinalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions) { }

        public override void ShowExam()
        {
            int grade = 0;
            foreach (var q in Questions)
            {
                q.Show();
                Console.Write("Your Answer: ");
                var input = Console.ReadLine();
                if (input != null && input.Trim().Equals(q.RightAnswer.AnswerText, StringComparison.OrdinalIgnoreCase))
                {
                    grade += q.Mark;
                    Console.WriteLine($"Correct! You earned {q.Mark} marks for this question.");
                }
                else
                {
                    Console.WriteLine("Incorrect. You earned 0 marks for this question.");
                }
            }
            int totalMark = 0;
            foreach (var q in Questions)
                totalMark += q.Mark;
            Console.WriteLine($"\nYour Total Grade: {grade}/{totalMark}");
        }
    }

    public class PracticalExam : Exam
    {
        public PracticalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions) { }

        public override void ShowExam()
        {
            int grade = 0;
            foreach (var q in Questions)
            {
                q.Show();
                Console.Write("Your Answer: ");
                var input = Console.ReadLine();
                Console.WriteLine($"Right Answer: {q.RightAnswer.AnswerText}");
                if (input != null && input.Trim().Equals(q.RightAnswer.AnswerText, StringComparison.OrdinalIgnoreCase))
                {
                    grade += q.Mark;
                    Console.WriteLine($"Correct! You earned {q.Mark} marks for this question.");
                }
                else
                {
                    Console.WriteLine("Incorrect. You earned 0 marks for this question.");
                }
            }
            int totalMark = 0;
            foreach (var q in Questions)
                totalMark += q.Mark;
            Console.WriteLine($"\nYour Total Grade: {grade}/{totalMark}");
        }
    }
}