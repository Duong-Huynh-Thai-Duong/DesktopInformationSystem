using System;
using System.Collections.Generic;
using System.Text;

namespace DesktopInformationSystem
{
    // MVC ARCHITECTURE: The Model layer. 
    // These classes represent the raw data structures of the application, completely isolated from how they are saved (Controller) or displayed (View).

    // BASE CLASS: PERSON
    public class Person
    {
        // ENCAPSULATION: We use auto-properties instead of raw public variables. 
        // This ensures the internal data state is protected, allowing us to easily add validation logic later if needed without breaking other code.
        public int Id { get; set; } // Critical hidden key used by the Controller to uniquely identify MySQL rows for Update/Delete operations
        public string Name { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }


        // Parameterized Constructor: Forces the initialization of essential data when a new object is created in memory
        public Person(string name, string telephone, string email, string role)
        {
            Name = name;
            Telephone = telephone;
            Email = email;
            Role = role;
        }

        // Default Constructor: Often required by C# behind the scenes for reflection, complex data-binding, or serialization operations
        public Person() { }

        // POLYMORPHISM (Base): The 'virtual' keyword explicitly grants permission to any child classes 
        // to override this method and provide their own specific implementation.
        public virtual string GetDetails()
        {
            return $"Name: {Name} | Phone: {Telephone} | Email: {Email}";
        }
    }

    // DERIVED CLASS: TEACHER
    // INHERITANCE: The Teacher class inherits all properties and methods from the Person base class, 
    // adhering to the "is-a" relationship and preventing redundant code.
    public class Teacher : Person
    {
        public double Salary { get; set; }
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }

        // The 'base' keyword safely passes the shared parameters up the hierarchy to the parent constructor,
        // leaving this constructor to only handle data unique to the Teacher.
        public Teacher(string name, string telephone, string email, double salary, string subject1, string subject2)
            : base(name, telephone, email, "Teacher")
        {
            Salary = salary;
            Subject1 = subject1;
            Subject2 = subject2;
        }

        public Teacher() { }

        // POLYMORPHISM (Derived): The 'override' keyword replaces the parent's generic method.
        // We call 'base.GetDetails()' to grab the parent's string, then append our unique Teacher data to it.
        public override string GetDetails()
        {
            return base.GetDetails() + $" | Salary: ${Salary} | Subjects: {Subject1}, {Subject2}";
        }
    }

    // DERIVED CLASS: ADMIN
    public class Admin : Person
    {
        public double Salary { get; set; }
        public bool IsFullTime { get; set; }
        public int WorkingHours { get; set; }

        // Similar to Teacher, we use 'base' to handle shared properties and focus on Admin-specific data in this constructor.
        public Admin(string name, string telephone, string email, double salary, bool isFullTime, int workingHours)
            : base(name, telephone, email, "Admin")
        {
            Salary = salary;
            IsFullTime = isFullTime;
            WorkingHours = workingHours;
        }

        public Admin() { }

        public override string GetDetails()
        {
            // Ternary operator (?) used for clean, inline conditional formatting
            string employmentType = IsFullTime ? "Full-Time" : "Part-Time";
            return base.GetDetails() + $" | Salary: ${Salary} | Status: {employmentType} ({WorkingHours} hrs/wk)";
        }
    }

    // DERIVED CLASS: STUDENT
    public class Student : Person
    {
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }
        public string Subject3 { get; set; }

        // Again, we leverage 'base' to handle the common Person data, allowing this constructor to focus solely on Student-specific properties.
        public Student(string name, string telephone, string email, string subject1, string subject2, string subject3)
            : base(name, telephone, email, "Student")
        {
            Subject1 = subject1;
            Subject2 = subject2;
            Subject3 = subject3;
        }

        public Student() { }

        public override string GetDetails()
        {
            return base.GetDetails() + $" | Subjects: {Subject1}, {Subject2}, {Subject3}";
        }
    }
}