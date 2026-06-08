using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using static System.Console;


public class Main_Class
{
    public static void Main()
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            string[] files = Directory.GetFiles(".", "../../../DLL/*.dll");

            Assembly[] asm = new Assembly[files.Length];

            for (int i = 0; i < files.Length; i++)
            {
                asm[i] = Assembly.LoadFrom(files[i]);
            }

            List<Type> types = new List<Type>();
            for (int i = 0; i < asm.Length; i++)
            {
                types.AddRange(asm[i].GetTypes());
            }
            WriteLine("Оголошені типи даних: \n");

            foreach (Type t in types)
            {
                WriteLine(t.FullName);
            }



            List<MethodInfo> methodinfo = new List<MethodInfo>();
            foreach (Type t in types)
                methodinfo.AddRange(t.GetMethods());


            WriteLine("\nМетоди:\n");

            foreach (MethodInfo info in methodinfo)
                WriteLine(info.Name);

            Type studentType = asm[2].GetType("StudentClass.Student");
            Type groupType = asm[0].GetType("AcademyGroup.Academy_Group");

            object group = Activator.CreateInstance(groupType, new object[] { 10 });


            object student1 = Activator.CreateInstance(studentType, new object[] { "Ivan", "Petrenko", 20, "111", 4.5, "A1" });
            object student2 = Activator.CreateInstance(studentType, new object[] { "Anna", "Krotova", 19, "222", 3.8, "A2" });
            object student3 = Activator.CreateInstance(studentType, new object[] { "Oleg", "Sidorovenko", 21, "333", 4.7, "A1" });


            methodinfo[1].Invoke(group, new object[] { student1 });
            methodinfo[1].Invoke(group, new object[] { student2 });
            methodinfo[1].Invoke(group, new object[] { student3 });


            int answer;
            WriteLine();
            
            do
            {
                WriteLine("1 - Show: ");
                WriteLine("2 - Add student: ");
                WriteLine("3 - Edit student (by surname): ");
                WriteLine("4 - Save to file: ");
                WriteLine("5 - Load from file: ");
                WriteLine("6 - Search student: ");
                WriteLine("7 - Remove by surname");
                WriteLine("0 - Exit: ");

                answer = int.Parse(ReadLine());


                switch (answer)
                {
                    case 1:
                        {
                            methodinfo[5].Invoke(group, null);
                            break;
                        }

                    case 2:
                        {
                            Write("Name: ");
                            string name = ReadLine();

                            Write("Surname: ");
                            string surname = ReadLine();

                            Write("Age: ");
                            int age = int.Parse(ReadLine());

                            Write("Phone: ");
                            string phone = ReadLine();

                            Write("GPA: ");
                            double gpa = double.Parse(ReadLine());

                            Write("Group number: ");
                            string groupNum = ReadLine();

                            object st = Activator.CreateInstance(studentType, new object[]
                                {name, surname, age, phone, gpa, groupNum});

                            methodinfo[1].Invoke(group, new object[] { st });
                            break;
                        }
                    case 3:
                        {
                            Write("Name: ");
                            string name = ReadLine();

                            Write("Surname: ");
                            string surname = ReadLine();

                            Write("Age: ");
                            int age = int.Parse(ReadLine());

                            Write("Phone: ");
                            string phone = ReadLine();

                            Write("GPA: ");
                            double gpa = double.Parse(ReadLine());

                            Write("Group number: ");
                            string groupNum = ReadLine();

                            object stud = Activator.CreateInstance(studentType, new object[]
                               {name, surname, age, phone, gpa, groupNum});

                            methodinfo[3].Invoke(group, new object[] { stud });

                            break;
                        }
                    case 4:
                        {
                            methodinfo[6].Invoke(group, null);
                            break;
                        }

                    case 5:
                        {
                            methodinfo[7].Invoke(group, null);
                            break;
                        }
                    case 6:
                        {
                            Write("Surname: ");
                            string s = ReadLine();

                            methodinfo[4].Invoke(group, new object[] { s });
                            break;
                        }
                    case 7:
                        {
                            Write("Surname to remove: ");
                            string rem = ReadLine();

                            object stude = Activator.CreateInstance(studentType);
                            studentType.GetProperty("Surname").SetValue(stude, rem);

                            methodinfo[2].Invoke(group, new object[] { stude });
                            break;
                        }
                }
            } while (answer != 0);

        }

        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
    }
}


        