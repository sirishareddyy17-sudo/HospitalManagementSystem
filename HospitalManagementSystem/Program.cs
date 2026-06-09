using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem
{
//    abstract class HospitalMember
//    {
//        //abstract class as Hospital member with common properties
//        public int ID { get; set; }
//        public string Name { get; set; }

//        public HospitalMember(int id, string name) //constructor
//        {
//            ID = id;
//            Name = name;
//        }
//    }


//    //  Drive 1.Patient Class from it
//    class Patient : HospitalMember
//    {
//        // using Encapsulation sensitive patient details contactnum directly not accsess
//        private string contactNumber;

//        public Patient(int id, string name, string contactNumber)
//            : base(id, name)
//        {
//            this.contactNumber = contactNumber;
//        }
//        //accessing hidden details by public method
//        public string GetContactNumber()
//        {
//            return contactNumber;
//        }
//    }

//    //Derived 2. Doctor Class from it
//    class Doctor : HospitalMember
//    {
//        public string Specialist { get; set; }

//        public Doctor(int id, string name, string specialist)
//            : base(id, name)
//        {
//            this.Specialist = Specialist;
//        }
//    }

//    class Appointment
//    {
//        public Patient Patient { get; set; }
//        public Doctor Doctor { get; set; }
//        public DateTime AppointmentDate { get; set; }

//        public Appointment(Patient Patient, Doctor Doctor, DateTime AppointmentDate)
//        {
//            this.Patient = Patient;
//            this.Doctor = Doctor;
//            this.AppointmentDate = AppointmentDate;
//        }

//        public void ScheduleAppointment()
//        {
//            Console.WriteLine("Appointment Scheduled");
//            Console.WriteLine("Patient : " + Patient.Name);
//            Console.WriteLine("Doctor  : " + Doctor.Name);
//            Console.WriteLine("Date    : " + AppointmentDate);
//        }

//        public void CancelAppointment()
//        {
//            Console.WriteLine("Appointment Cancelled");
//        }
//    }


//    //POLYMORPHISM
//    abstract class Bill
//    {
//        public double Amount { get; set; }

//        public abstract void GenerateBill();

//        public void PayBill()
//        {
//            Console.WriteLine("Bill Paid Successfully");
//        }
//    }

//    class InPatientBill : Bill
//    {
//        public override void GenerateBill()
//        {
//            Console.WriteLine("In-Patient Bill Generated");
//            Console.WriteLine("Room Charges Included");
//            Console.WriteLine("Total Amount : " + Amount);
//        }
//    }

//    class OutPatientBill : Bill
//    {
//        public override void GenerateBill()
//        {
//            Console.WriteLine("Out-Patient Bill Generated");
//            Console.WriteLine("Consultation Charges Included");
//            Console.WriteLine("Total Amount : " + Amount);
//        }
//    }





//    internal class Program
//    {
//        static void Main(string[] args)
//        {

//            // Register Patient
//            Patient patient = new Patient(101, "Ravi", "9876543210");

//            Console.WriteLine("Patient Registered");
//            Console.WriteLine("ID : " + patient.ID);
//            Console.WriteLine("Name : " + patient.Name);
//            Console.WriteLine("Contact : " + patient.GetContactNumber());

//            Console.WriteLine();

//            // Add Doctor
//            Doctor doctor = new Doctor(201, "Dr. Kumar", "Cardiology");

//            Console.WriteLine("Doctor Added");
//            Console.WriteLine("ID : " + doctor.ID);
//            Console.WriteLine("Name : " + doctor.Name);
//            Console.WriteLine("Specialist : " + doctor.Specialist);

//            Console.WriteLine();

//            // Schedule Appointment

//            Appointment appointment =
//                new Appointment(patient, doctor, DateTime.Now);

//            appointment.ScheduleAppointment();

//            Console.WriteLine();

//            // Generate Bill (Polymorphism)
//            Bill bill = new InPatientBill();
//            bill.Amount = 5000;

//            bill.GenerateBill();
//            bill.PayBill();

//            Console.WriteLine();

//            // Cancel Appointment
//            appointment.CancelAppointment();
//        }

//    }

    public class CollegeDetails
{
    public int clgid;
    public string clgname;

    public class Student : CollegeDetails
    {
        public int stdid;
        public string stdname;
        private string stdcontact;

        public void SetContact(string Contact)
        {
            stdcontact = Contact;
        }
        public string Getcontact()
        {
            return stdcontact;
        }
        public void Details()
        {
            Console.WriteLine($"College id {clgid},college name is{clgname},student id {stdid},student name {stdname},student contactnumber{stdcontact}");
        }
    }
    public class location : CollegeDetails
    {
        public string Address;
        public void Clgadd()
        {
            Console.WriteLine($"College name {clgname},college address{Address}");
        }
    }
    public class Admission
    {
        public int Addmissionnum;
        public CollegeDetails college;
        public Student student;
        public DateTime Addmissiondate;
        public void JoinAddmission()
        {
            Console.WriteLine($"std addmission number{Addmissionnum},Addmission date{Addmissiondate}");
        }
        public void CancelAdmission()
        {
            Console.WriteLine($"std addmission number{Addmissionnum},Addmission date{Addmissiondate}");
        }
    }
    public interface Ifee
    {
        void Stdfee();
    }
    public class Studentfee : Ifee
    {
        public CollegeDetails college;
        public Student student;
        public double Fees;
        public void Stdfee()
        {
            Console.WriteLine($" name is{student.stdname},fee is{Fees}");
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student std = new Student { clgid = 123, clgname = "jntu", stdid = 11, stdname = "sirisha" };
            std.SetContact("9988776655");
            std.Details();
            location l = new location { clgname = "JNTUH", Address = "Hyderabad" };
            l.Clgadd();
            Admission ad = new Admission { Addmissionnum = 22222, Addmissiondate = DateTime.Now.AddDays(2) };
            ad.JoinAddmission();
            ad.CancelAdmission();
            Studentfee sf = new Studentfee { Fees = 75000 };


        }
    }
}
}
