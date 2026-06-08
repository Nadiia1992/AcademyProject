using System;
using System.IO;
using System.Text;
using StudentClass;
using classPerson;
using System.Collections;




namespace AcademyGroup
{

    public class Academy_Group : IEnumerable
    {
        Student[] students;
        public int count;


        public int Count
        {
            get { return count; }
        }

        public Academy_Group(int size)
        {
            students = new Student[size];
            count = 0;
        }

        public Academy_Group(Academy_Group other)
        {
            students = new Student[other.students.Length];
            count = other.count;

            for (int i = 0; i < count; i++)
            {
                students[i] = new Student(other.students[i].Name, other.students[i].Surname, other.students[i].Age, other.students[i].Phone, other.students[i].GPA, other.students[i].GroupNumber);
            }
        }

        public void AddStudent(Student student)
        {
            if (count >= students.Length)
            {
                throw new ArgumentException("No place for adding!");
            }
            else
            {
                students[count] = student;
                count++;
            }
        }

        public void RemoveStudent(Student student)
        {

            for (int i = 0; i < count; i++)
            {

                if (student.Surname == students[i].Surname)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        students[j] = students[j + 1];
                    }

                    count--;
                    return;
                }
            }
        }
        public void EditStudent(Student student)
        {
            for (int i = 0; i < count; i++)
            {

                if (student.Surname == students[i].Surname)
                {
                    students[i] = student;
                    return;

                }
            }
            Console.WriteLine("Student not found!");

        }

        public void SearchStudent(string surname)
        {
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                if (students[i].Surname == surname)
                {
                    students[i].Print();
                    found = true;
                }
            }
            if (!found)
            {
                Console.WriteLine("Student not found!");
            }
        }

        public void Print()
        {
            for (int i = 0; i < count; i++)
            {
                students[i].Print();
            }
        }


        public void Save()
        {
            string SaveFile = "students.txt";

            using (StreamWriter SaveWriter = new StreamWriter(SaveFile))
            {
                for (int i = 0; i < count; i++)
                {
                    SaveWriter.WriteLine($"{students[i].Name}, {students[i].Surname}, {students[i].Age}, {students[i].Phone}, {students[i].GPA}, {students[i].GroupNumber}");
                }
            }

        }

        public void Load()
        {
            using (FileStream fs = new FileStream("students.txt", FileMode.Open))
            using (StreamReader Reader = new StreamReader(fs, Encoding.UTF8))
            {
                Console.WriteLine(Reader.ReadToEnd());
            }
        }

        public IEnumerator GetEnumerator()
        {
            Console.WriteLine("\n============ GetEnumerator working: ==============\n");
            for (int i = 0; i < students.Length; i++)
                yield return students[i];
        }

    }
}