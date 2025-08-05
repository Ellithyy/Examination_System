using System;

namespace Examination_System
{
    public abstract class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answer[] Answers { get; set; }
        public Answer RightAnswer { get; set; }

        protected Question(string header, string body, int mark, Answer[] answers, Answer rightAnswer)
        {
            Header = header;
            Body = body;
            Mark = mark;
            Answers = answers;
            RightAnswer = rightAnswer;
        }

        public abstract void Show();

        public object Clone()
        {
            var clonedAnswers = (Answer[])Answers.Clone();
            return MemberwiseClone();
        }

        public int CompareTo(Question other)
        {
            return Mark.CompareTo(other.Mark);
        }

        public override string ToString()
        {
            return $"{Header}\n{Body}\nMark: {Mark}";
        }
    }

    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string header, string body, int mark, Answer[] answers, Answer rightAnswer)
            : base(header, body, mark, answers, rightAnswer) { }

        public override void Show()
        {
            Console.WriteLine(ToString());
            foreach (var ans in Answers)
                Console.WriteLine(ans);
        }
    }

    public class MCQQuestion : Question
    {
        public MCQQuestion(string header, string body, int mark, Answer[] answers, Answer rightAnswer)
            : base(header, body, mark, answers, rightAnswer) { }

        public override void Show()
        {
            Console.WriteLine(ToString());
            foreach (var ans in Answers)
                Console.WriteLine(ans);
        }
    }

    public class PracticalMCQQuestion : MCQQuestion
    {
        public PracticalMCQQuestion(string header, string body, int mark, Answer[] answers, Answer rightAnswer)
            : base(header, body, mark, answers, rightAnswer) { }

        public override void Show()
        {
            base.Show();
            Console.WriteLine($"Right Answer: {RightAnswer.AnswerText}");
        }
    }
}