using Demo.Binding;
using Demo.InternalInterface;
using Demo.Overloading;
using Demo.Overriding;
using Type = Demo.InternalInterface.Type;
using TypeA = Demo.InternalInterface.TypeA;
using TypeB = Demo.InternalInterface.TypeB;
using TypeC = Demo.InternalInterface.TypeC;

namespace Demo
{
    internal class Program
    {
        #region Methods Overloading 

        //public static int SumNumbers(int a, int b)
        //{
        //    return a + b;
        //}
        //public static int SumNumbers(int a, int b, int c)
        //{
        //    return a + b + c;
        //}
        //public static double SumNumbers(double a, double b)
        //{
        //    return a + b;
        //}
        //public static double SumNumbers(int a, double b)
        //{
        //    return a + b;
        //}
        public static int SumNumbers(int a, int b)
        {
            return a + b;
        }
        public static int SumNumbers(int a, int b, int c)
        {
            return a + b + c;
        }
        public static double SumNumbers(double a, double b)
        {
            return a + b;
        }
        public static double SumNumbers(int a, double b)
        {
            return a + b;
        }
         public static void ProccessEmployee (Employee employee)
         {
                if (employee is not null)
                {
                    employee.GetEmployeeType();
                    employee.GetEmployeeDate();

                }
         }
       
        public static void PrintFiveNumbersSeries(ISeries series)
        {
            if (series is not null)
            {
                for (int i = 0; i < 5; i++)
                {

                    Console.WriteLine(series.Current);
                    series.GetNext();

                }
                series.Reset(); // This will not work if Reset is private in the interface
            }
            else
            {
                return;
                    }
        }

        #endregion

        #region Operators Overloading 


        #endregion

        static void Main(string[] args)
        {
            #region Overloading
            //int A = 10, B = 20, C = 30;
            ////int result = SumTwoNumbers(A, B);
            ////Console.WriteLine($"The sum of {A} and {B} is: {result}");
            //int result = SumNumbers(A, B, C);
            //Console.WriteLine(result);
            #endregion

            #region Operators Overloading 
            //Complex C1 = new Complex() { Real = 10, Img = 5 };

            //Console.WriteLine($"C1 => {C1}");
            //Complex C2 = new Complex() { Real = 6, Img = 3 };
            //Console.WriteLine($"C2 => {C2}");
            //Console.WriteLine("=============================");
            ////Complex C3 = C1 - C2;
            ////Console.WriteLine($"C3 => {C3}");
            ////C3++;
            ////Console.WriteLine($"C3 ++ => {C3}");
            ////C3--;
            ////Console.WriteLine($"C3 -- => {C3}");

            ////if (C1 > C2)
            ////    Console.WriteLine(" C1 > C2 ");
            ////else
            ////    Console.WriteLine(" C1 < C2 ");
            ////string Z = (string)C2;
            ////int X = (int)C2;

            #endregion

            #region Casting Operators Overloading 
            //User user = new User()
            //{
            //    Id = 10,
            //    FullName = "Mostafa Hany",
            //    Email = "Mostafa@Gmail.Com",
            //    Password = "P@sswOrd",
            //    SecurityStamp = Guid.NewGuid()
            //};

            //UserViewModel userViewModel = (UserViewModel)user;
            //Console.WriteLine(userViewModel.Id);
            //Console.WriteLine(userViewModel.FirstName);
            //Console.WriteLine(userViewModel.LastName);
            //Console.WriteLine(userViewModel.Email);
            #endregion


            #region Overriding

            //TypeA typeA = new TypeA(1);
            //typeA.A = 1;
            //typeA.MyFun01();
            //typeA.MyFun02();

            //TypeB typeB = new TypeB(1,2);
            //typeB.A = 10;
            //typeB.B = 20;
            //typeB.MyFun01();
            //typeB.MyFun02();
            #endregion


            #region Binding

            #region ex1
            //TypeA typeA = new TypeB(1, 2); //typeARef.b; //invalid
            ////typeARef.B; //invalid
            //typeA.A = 100; // valid

            //typeA.MyFun01(); // non virtual metohd new resclve at compile time based on the type of  reference
            //// Static Binding || Early Binding
            //// Override [NEW]

            ///////////////////////////////////////////
            //typeA.MyFun02(); //  virtual method override using  override keywords Resolve at runtime based on the type of object
            ////    Dynamic Binding || Late Binding

            #endregion

            #region ex2

            //FullTimeEmployee fullTimeEmployee = new FullTimeEmployee(10, "nouri", 25, 2000);
            //ProccessEmployee(fullTimeEmployee);
            //PartTimeEmployee partTimeEmployee = new PartTimeEmployee(20, "Ahmed", 30, 100 , 10 );
            //ProccessEmployee(partTimeEmployee);
            #endregion

            #region EX3
            //TypeC typeC = new TypeC(1,2,3);
            //typeC.A = 10;
            //typeC.B = 20;
            //typeC.C = 30;
            //typeC.MyFun01();
            //typeC.MyFun02();
            //TypeB typeC1 = new TypeC(1, 2,3); // typeC1 is TypeB not TypeC
            //typeC1.A = 100; // valid
            //typeC1.B = 200; // valid
            ////typeC1.C = 300; // invalid
            //typeC1.MyFun01(); // non virtual method new resolve at compile time based on the type of reference
            //typeC1.MyFun02(); // virtual method override using override keywords Resolve at runtime based on the type of object

            //TypeA typeD = new TypeD(1, 2, 3, 4);
            //typeD.A = 10;
            ////typeD.B = 20;
            ////typeD.C = 30;
            ////typeD.D = 40;
            //typeD.MyFun01();
            //typeD.MyFun02();

            //TypeB typeB = new TypeD(1, 2, 3, 4); // typeB is TypeD not TypeB
            //typeB.A = 10; // valid
            //typeB.B = 20; // valid
            ////typeB.C = 30; // invalid
            ////typeB.D = 40; // invalid
            //typeB.MyFun01(); // non virtual method new resolve at compile time based on the type of reference
            //typeB.MyFun02(); // virtual method override using override keywords Resolve at runtime based on the type of object
            ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            //TypeC typeC = new TypeD(1, 2, 3, 4); // typeC is TypeD not TypeC
            //typeC.A = 10; // valid
            //typeC.B = 20; // valid
            //typeC.C = 30; // valid
            ////typeC.D = 40; // invalid
            //typeC.MyFun01(); // non virtual method new resolve at compile time based on the type of reference
            //typeC.MyFun02(); // virtual method override using override keywords Resolve at runtime based on the type of object

            //TypeA typeA = new TypeE(1,2,3,4,5);
            //TypeB typeB = new TypeE(1, 2, 3, 4, 5); 
            //TypeC typeC = new TypeE(1, 2, 3, 4, 5);
            //TypeD typeD = new TypeE(1, 2, 3, 4, 5);
            //typeA.MyFun02();
            //typeB.MyFun02();
            //typeC.MyFun02();
            //typeD.MyFun02();

            #endregion
            #endregion

            #region interface
            #region ex1
            //IType type = new Type();
            //type.MyProperty = 10;
            //type.MyMethod();
            //type.Print();

            //Type type = new Type();
            //type.MyProperty = 10;
            //type.MyMethod();
            ////type.Print(); // invalid because Print is private method in interface

            #endregion

            #region ex2
            //TypeA typeA = new TypeA();
            //PrintFiveNumbersSeries(typeA);

            //TypeB typeB = new TypeB();
            //PrintFiveNumbersSeries(typeB);

            //TypeC typeC = new TypeC();
            //PrintFiveNumbersSeries(typeC);
            #endregion

            #region EX3
            //Car car = new Car();
            //Car.
            IMoveOnAir airplane = new Airplane();
            //airplane.Speed = 200;
            airplane.Bacward();

            #endregion
            #endregion

            //MoveOnGround
            //MoveOnAir
            //Car
            //Airplane
            //Vehicle
        }
    }
}
