
using EF_Demo2.Context;
using EF_Demo2.Models;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main(string[] args)
    {
        using CompanyDBcontext_2 context1 = new CompanyDBcontext_2();

        #region add

        //Department dept1 = new Department
        //{
        //    dateofcreation = DateTime.Now,
        //    //DeptId = 1,
        //    Name = "department 1",

        //};

        //Employee emp1 = new Employee
        //{


        //    Name = "mohamed",
        //    Age = 20,
        //    Email = "mh47cr7@gmail.com",
        //    address = "menofia",
        //    Password = "skjdhsdf",
        //    salary = 20000,
        //    Test = "test"

        //};

        //Console.WriteLine(context1.Entry(emp1).State);
        ////context1.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.TrackAll;

        //context1.Add(emp1);
        //context1.Add(dept1 );
        //Console.WriteLine(context1.Entry(emp1).State);
        //Console.WriteLine($"Employee Id is {emp1.Id} before saving");
        //context1.SaveChanges();
        //Console.WriteLine(context1.Entry(emp1).State);
        //Console.WriteLine($"Employee Id is {emp1.Id} after saving");

        #endregion

        #region retrieve


        //var employee = context1.Employees.FirstOrDefaultAsync(employee => employee.Id == 2).Result;
        //Console.WriteLine(employee.Name);

        //var employee = context1.Employees.AsNoTracking().FirstOrDefaultAsync(employee => employee.Id == 2).Result;
        //employee.Name="Test";

        //if (employee is not null){

        //    Console.WriteLine(context1.Entry(employee).State);
        //    Console.WriteLine(employee.Name);   

        //}

        #endregion

        #region Update
        //var employee = context1.Employees.AsNoTracking().FirstOrDefaultAsync(employee => employee.Id == 2).Result;

        //if (employee is not null)
        //{

        //    Console.WriteLine(context1.Entry(employee).State);
        //    Console.WriteLine(employee.Name);

        //    employee.Name = "ahmed";
        //    Console.WriteLine(context1.Entry(employee).State);
        //    Console.WriteLine(employee.Name);

        //    context1.SaveChanges();
        //    Console.WriteLine(context1.Entry(employee).State);
        //}


        #endregion

        #region Delete

        var employee = context1.Employees.AsNoTracking().FirstOrDefaultAsync(employee => employee.Id == 2).Result;

        if (employee is not null)
        {


            //Console.WriteLine(context1.Entry(employee).State);
            //context1.Remove(employee);
            //context1.SaveChanges();
            //Console.WriteLine(context1.Entry(employee).State);
        }


        #endregion



    }
}