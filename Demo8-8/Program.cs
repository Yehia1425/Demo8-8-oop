

using Demo8_8.BindingExapmle02;
using Demo8_8.Interface;
using Demo8_8.InterfaceEx02;
using Demo8_8.InterfaceEx03;
using Type = Demo8_8.Interface.Type;

namespace Demo8_8
{
    internal class Program
    {
        #region Overloading
        //public static void ProcessEmployees(Employee employee) //employee=> FullTimeEmployee(10, "Yehia", 20, 20000); //PartTimeEmployee(11, "Ahmed", 25, 100, 50); 

        //{
        //    if (employee is not null) {
        //        employee.GetEmployeeData(); //1-Static Polymorphism [Static-Binding / Early-Binding]
        //        employee.GetEmployeeType(); //1-Dynamic Polymorphism [Dynamic-Binding / Late-Binding]


        //    }
        //}

        //Overload

        //public static void ProcessEmployees(PartTimeEmployee employee) //employee=> PartTimeEmployee(11, "Ahmed", 25, 100, 50);

        //{
        //    if (employee is not null)
        //    {
        //        employee.GetEmployeeData(); //1-Static Polymorphism [Static-Binding / Early-Binding]
        //        employee.GetEmployeeType(); //1-Dynamic Polymorphism [Dynamic-Binding / Late-Binding]


        //    }
        //} 
        #endregion

        #region Interface
        static void PrintOfSeries(ISeries series)
        {
            if (series is not null)
            {
                for (int i = 0; i <= 5; i++)
                {
                    Console.WriteLine(series.Current);
                    series.GetNext();

                }

                series.Reset();
            }

            else
            {
                return;
            }
        } 
        #endregion 
        static void Main(string[] args)
        {
            #region Overriding

            #region Example 01
            //TypeA refBase= new TypeB(1,2);
            ////Reference from parent can refer to an object of type or any type inherit from typeA

            ////Binding : Reference from parent [Base] refer to an object from child
            //refBase.A = 20;
            ////refBase.B = 10; //Invalid
            //refBase.MyFun01();//1-Static Polymorphism [Static-Binding / Early-Binding]
            //                  //2-calling in compilation time => Based in Reference Type 
            //                  //3-method based on reference type 
            //                  // ====================================

            //refBase.MyFun02();//1-Dynamic Polymorphism [Dynamic-Binding / Late-Binding]
            //                  //2-Run time
            //                  //3-This MyFun02():TypeB=>A:10 , B:20 
            //                  //4-MyFun02()=>Virtual
            //                  //5-Method overrided by keyword 'Override'
            //                  //6-Resolve at run time based on object type


            #endregion

            #region Binding
            //FullTimeEmployee fullTimeEmployeeObl = new FullTimeEmployee(10, "Yehia", 20, 20000);
            //ProcessEmployees(fullTimeEmployeeObl);

            //PartTimeEmployee partTimeEmployeeObl = new PartTimeEmployee(11, "Ahmed", 25, 100, 50); 
            //ProcessEmployees(partTimeEmployeeObl);

            //SpecialEmployee specialEmployeeObj=new SpecialEmployee(12, "Ali", 30, 30000, 1000);
            //ProcessEmployees(specialEmployeeObj);
            #endregion

            #region Binding02
            // TypeA typeARef = new TypeB(1, 2);

            // typeARef.A = 20;
            //// typeARef.B = 10;//Invalid
            // typeARef.MyFun01(); //1-Static Polymorphism [Static-Binding / Early-Binding] calling in Reference compilation time
            // typeARef.MyFun02(); //1-Dynamic Polymorphism [Dynamic-Binding / Late-Binding] calling object Run time

            //TypeA typeARef = new TypeC(1, 2, 3);

            //typeARef.A = 20;
            ////typeARef.B = 10; //Invalid
            ////typeARef.C = 20; //Invalid

            //typeARef.MyFun01(); //1-Static Polymorphism [Static-Binding / Early-Binding] calling in Reference compilation time
            //typeARef.MyFun02(); //1-Dynamic Polymorphism [Dynamic-Binding / Late-Binding] calling object Run time

            // TypeB typeARef = new TypeC(1, 2, 3);

            // typeARef.A = 20;
            // typeARef.B = 10; 
            //// typeARef.C = 20; //Invalid

            // typeARef.MyFun01(); //1-Static Polymorphism [Static-Binding / Early-Binding] calling in Reference compilation time
            // typeARef.MyFun02(); //1-Dynamic Polymorphism [Dynamic-Binding / Late-Binding] calling object Run time


            //TypeA typeARef = new TypeD(1, 2, 3,4);

            ////typeARef.A = 20;
            //////typeARef.B = 10; //Invalid
            //////typeARef.C = 20; //Invalid

            //typeARef.MyFun01(); //1-Static Polymorphism [Static-Binding / Early-Binding] calling in Reference compilation time
            //typeARef.MyFun02(); //1-Dynamic Polymorphism [Dynamic-Binding / Late-Binding] calling object Run time


            //TypeB typeARef = new TypeD(1, 2, 3,4);

            //typeARef.A = 20;
            //typeARef.B = 10;
            //// typeARef.C = 20; //Invalid

            //typeARef.MyFun01(); //1-Static Polymorphism [Static-Binding / Early-Binding] calling in Reference compilation time
            //typeARef.MyFun02(); //1-Dynamic Polymorphism [Dynamic-Binding / Late-Binding] calling object Run time

            //TypeC typeARef = new TypeD(1, 2, 3, 4);

            //typeARef.A = 20;
            //typeARef.B = 10;

            //typeARef.MyFun01(); //1-Static Polymorphism [Static-Binding / Early-Binding] calling in Reference compilation time
            //typeARef.MyFun02(); //1-Dynamic Polymorphism [Dynamic-Binding / Late-Binding] calling object Run time

            TypeA typeARef = new TypeE(1, 2, 3, 4, 5);
            TypeB typeBRef = new TypeE(1, 2, 3, 4, 5);
            TypeC typeCRef = new TypeE(1, 2, 3, 4, 5);
            TypeD typeDRef = new TypeE(1, 2, 3, 4, 5);

            //typeARef.MyFun01();
            //typeARef.MyFun02();

            //typeBRef.MyFun01();
            //typeBRef.MyFun02();

            //typeCRef.MyFun01();
            //typeCRef.MyFun02();

            //typeDRef.MyFun01();
            //typeDRef.MyFun02();  

            #endregion


            #endregion

            #region Interface
            #region Example 01
            // IType refType;
            // //Declare reference from Type 'IType'
            // //This reference can refer to an object of any class will implement interface'IType'
            // //Clr will Allocate 4 Unintialized Bytes in Stack 

            // refType = new Type();
            // refType.MyProperty = 10;
            // refType.MyMethod();
            // refType.Print();

            // //the only way to reach default implemented method in interface
            // //is from reference from interface itself

            // Type type = new Type();
            // type.MyProperty = 20;
            // type.MyMethod();
            //// type.Print();//invalid
            #endregion

            #region Example02

            //FirstSeries firstSeriesObj = new FirstSeries();
            //PrintOfSeries(firstSeriesObj);

            //SecondSeries secondSeriesObj = new SecondSeries();
            //PrintOfSeries(secondSeriesObj);

            //ThiredSeries thiredSeriesObj = new ThiredSeries();
            //PrintOfSeries(thiredSeriesObj);
            #endregion

            #region Example03
//            Car carObj = new Car();
//            carObj.Speed = 100;
//            carObj.Forward();
//            carObj.Backward();
//            carObj.Left();
//            carObj.Right();


              //Car Move Forward
              //Car Move Backward
              //Car Move Left
              //Car Move Right


            //AirPlane airPlaneObj = new AirPlane();
            //airPlaneObj.Speed = 200;

            //IMoveOnGround moveAirPlaneGroundObj = new AirPlane();
            //moveAirPlaneGroundObj.Backward();
            //moveAirPlaneGroundObj.Forward();
            //moveAirPlaneGroundObj.Left();
            //moveAirPlaneGroundObj.Right();


             // Air Plane Move Backward On Ground
             //Air Plane Move Forward On Ground
             //Air Plane Move Left On Ground
             //Air Plane Move Right On Ground

            //IMoveOnAir moveOnAiroBJ = new AirPlane();
            //moveOnAiroBJ.Backward();
            //moveOnAiroBJ.Forward();
            //moveOnAiroBJ.Left();
            //moveOnAiroBJ.Right();

            //Air Plane Move Backward On Air
            //Air Plane Move Forward On Air
            //Air Plane Move Left On Air
            //Air Plane Move Right On Air

            #endregion

            #endregion
        }
    }
}
