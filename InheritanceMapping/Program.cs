using InheritanceMapping;
using InheritanceMapping.Models2;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

using (EslamFrontDbContext dbContext = new EslamFrontDbContext())
{
    PartTimeEmployee partTimeEmployee = new PartTimeEmployee() { 
        //Id=1,
        Name="Eslam",
        Age=23,
        Address="Cairo@gmail.com",
        Salary=10_000,
        StartDate=DateTime.Now
    };
    PartTimeEmployee partTimeEmployee1 = new PartTimeEmployee()
    {
        //Id = 2,
        Name = "Tamer",
        Age = 50,
        Address = "tamer@gmail.com",
        Salary = 20_000,
        StartDate = DateTime.Now
    };
    FullTimeEmployee fullTimeEmployee = new FullTimeEmployee() {
        //Id=3,
        Name="Emad",
        Address="Giza@gmail.com",
        CountofHours=50,
        HourRate=3000
    };

    dbContext.Employees.Add(partTimeEmployee); //Add Locally
    //
    dbContext.Employees.Add(partTimeEmployee1); //Add Locally
    //
    dbContext.Employees.Add(fullTimeEmployee);
    //
    dbContext.SaveChanges();
    //
    //var FTEmployee = (from P in dbContext.fullTimeEmployees
    //                  select P).FirstOrDefault();
    //if(fullTimeEmployee is not null)
    //{
    //    Console.WriteLine($"{fullTimeEmployee.Name}");
    //}
    //var PTEmployee = (from P in dbContext.partTimeEmployees
    //                  select P).FirstOrDefault();
    //if(PTEmployee is not null)
    //{
    //    Console.WriteLine($"{partTimeEmployee.Name} :: {partTimeEmployee.Age}");
    //}
    //var Employee = from P in dbContext.Employees.OfType<PartTimeEmployee>()
    //               select P;
    //if(Employee is not null)
    //{
    //    foreach(var item in Employee)
    //    {
    //        Console.WriteLine($"Employee is :{item.Name} :: {item.Age}");
    //    }
    //}
    //dbContext.Employees.Add(fullTimeEmployee);
    //dbContext.Employees.Add(partTimeEmployee);
    ////
    //dbContext.SaveChanges();
    //
    var Result = dbContext.Employees.Local.Any(E => E.Age != null); //no database interaction
    Console.WriteLine($"Result :: {Result}");
    Result = dbContext.Employees.Local.Any(E => E.Age != null);
    Console.WriteLine($"Result :: {Result}");
    //
    var Employee01 = dbContext.Employees.FirstOrDefault();
    if(Employee01 is not null)
    {
        Console.WriteLine($"Employee Id is :{Employee01.Id} Employee Name is :{Employee01.Name}");
    }
    var Result1 = dbContext.Employees.Local.Any(E => E.Age == null);
    Console.WriteLine($"Result :: {Result1}");
    //
    using (NorthWindContext northWindContext = new NorthWindContext())
    {
        var QW = northWindContext.Products.FromSqlRaw("select * from Products where ProductId=1").ToList(); //DQL
        var QWE = northWindContext.Products.FromSqlInterpolated($"select * from Products where ProductId=1").ToList();//DQL
        foreach(var item in QW)
        {
            Console.WriteLine(item.ProductName);
        }
        //DML
        var Q2 = northWindContext.Database.ExecuteSqlRaw("update Products\r\nset ProductName=\"Coffee\"\r\nwhere ProductId=1");
        var Q3 = northWindContext.Database.ExecuteSqlInterpolated($"update Products\r\nset ProductName=\"Coffee\"\r\nwhere ProductId=1");
    }



}
