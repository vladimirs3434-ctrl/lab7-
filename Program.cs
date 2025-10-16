using System;

namespace lab8
{


    class Program
    {
        static void Main(string[] args)
        {
            Person bob = new(68);
            bob.Checkage();
            Person tom = new(37);
            tom.Checkage();
            Console.WriteLine(Person.reyireAge);
            Person.reyireAge = 67;
        }

    }
    internal class Person
    {
        int age;
        public static int reyireAge = 65;
        public Person(int age)
        {
            this.age = age;
        }
        public void Checkage()
        {
            if (age >= reyireAge)
            {
                Console.WriteLine("Ты пенсия");
            }
            else
            {
                Console.WriteLine($"До пенсии тебе: {reyireAge - age}");
            }
        }

    }
}









//    internal class Program
//    {
//        //static void Main(string[] args) {
//        //    Person bob = new(68);
//        //    bob.Checkage();
//        //    Person tom = new(37);
//        //    tom.Checkage();
//        //    Console.WriteLine(Person.reyireAge);
//        //    Person.reyireAge = 67;
//            //BankAccount bankAccount = new BankAccount();
//            //bankAccount.Deposit(50);
//            //bankAccount.Withdraw(23);

//            //Person person = new();
//            //Person.Print();
//            //Console.WriteLine();

//            //television tv = new television();
//            //tv.SetVolume(70);
//            //tv.SetVolume(145);

//            //Player player = new Player();
//            //Console.WriteLine(player.Gethealth());
//            //player.TakeDamage(50);


//            //{
//            //Student student = new Student();
//            //Student student2 = new Student("Denis");
//            //Student student3 = new Student("Anton", 19);
//            //Student student4 = new Student("Vika", 18, "ISp-231");
//            ////    Student student2 = new();
//            ////    Console.WriteLine(student);
//            ////    student.name = "Vika";
//            ////    student.age = 18;
//            ////    student.group = "ISP-231";
//            //student.PrintInfo();

//            //    student2.name = "Natyasha";
//            //    student2.age = 18;
//            //    student2.group = "ISP-231";
//            //    student2.PrintInfo();
//            //    Console.WriteLine($"{student} совершенолетний - {student.IsAdult()}");
//            //car car1 = new car();
//            //car1.model = "audi";
//        }
//    }
//    //class Person {
//    //    static public void Print() {
//    //        Console.WriteLine("HEllo");
//    //    }

//    //}

//}}


