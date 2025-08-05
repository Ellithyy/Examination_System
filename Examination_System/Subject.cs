using System;

namespace Examination_System
{
    public class Subject : ICloneable, IComparable<Subject>
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam Exam { get; set; }

        public Subject(int id, string name)
        {
            SubjectId = id;
            SubjectName = name;
        }

        public void CreateExam(Exam exam)
        {
            Exam = exam;
        }

        public object Clone()
        {
            var clonedSubject = (Subject)this.MemberwiseClone();
            clonedSubject.Exam = (Exam)Exam?.Clone();
            return clonedSubject;
        }

        public int CompareTo(Subject other)
        {
            return SubjectId.CompareTo(other.SubjectId);
        }

        public override string ToString()
        {
            return $"Subject: {SubjectName} (ID: {SubjectId})";
        }
    }
}