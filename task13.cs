using System.Collections;
using System.Security.Claims;
using System.Text;

namespace ConsoleApp21
{

    public class User
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public User(string name, string surname, string email, string phone)
        {
            Name = name;
            Surname = surname;
            Email = email;
            Phone = phone;
        }

        public override string ToString()
        {
            return $"{Name} {Surname}";
        }


    }

    public class Doctor
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Experience { get; set; }

        public Doctor(string name, string surname, int experience)
        {
            Name = name;
            Surname = surname;
            Experience = experience;
        }

        public override string ToString()
        {
            return $"{Name} {Surname} tecrube: {Experience} il";
        }
    }

    public class Department
    {
        public string Name { get; set; }
        public List<Doctor> Doctors { get; set; }

        public Department(string name, List<Doctor> doctors)
        {
            Name = name;
            Doctors = doctors;
        }

        public override string ToString()
        {
            return $"{Name}";
        }
    }

    public class Appointment
    {
        public User User { get; set; }
        public Doctor Doctor { get; set; }
        public string Date { get; set; }
        public string TimeSlot { get; set; }

        public Appointment(User user, Doctor doctor, string date, string timeSlot)
        {
            User = user;
            Doctor = doctor;
            Date = date;
            TimeSlot = timeSlot;
        }

        public override string ToString()
        {
            return $"{User.Name} {User.Surname} {User.Email} {User.Phone} {Doctor.Name} {Doctor.Surname} {Date} {TimeSlot}";
        }
    }
    internal class Program
    {
        static string SaatSec(List<Appointment> appointments, Doctor doctor, string date, string[] slots)
        {
            Console.Write("Saatı secin 1-3: ");
            string secim = Console.ReadLine();
            string slot;

            if (secim == "1")
            {
                slot = slots[0];
            }
            else if (secim == "2")
            {
                slot = slots[1];
            }
            else if (secim == "3")
            {
                slot = slots[2];
            }
            else
            {
                Console.WriteLine("Sehv secim etdiniz.");
                return SaatSec(appointments, doctor, date, slots);
            }

            foreach (Appointment item in appointments)
            {
                if (item.Doctor == doctor && item.Date == date && item.TimeSlot == slot)
                {
                    Console.WriteLine("Bu vaxt artıq rezerv olunub,basqa vaxt secin.");
                    return SaatSec(appointments, doctor, date, slots);
                }
            }

            return slot;
        }
        static void Main(string[] args)
        {
            List<Department> departments = new List<Department>
    {
        new Department("Pediatriya", new List<Doctor>
        {
            new Doctor("Aynur", "Məmmədova", 8),
            new Doctor("Rəşad", "Əliyev", 12),
            new Doctor("Nigar", "Hüseynova", 5)
        }),
        new Department("Travmatologiya", new List<Doctor>
        {
            new Doctor("Həsən", "Quliyev", 15),
            new Doctor("Elvin", "İsmayılov", 7)
        }),
        new Department("Stomatologiya", new List<Doctor>
        {
            new Doctor("Leyla", "Kərimova", 10),
            new Doctor("Tural", "Həsənov", 4),
            new Doctor("Səbinə", "Rzayeva", 9),
            new Doctor("Orxan", "Babayev", 6)
        })
    };

            string[] slots = { "09:00-11:00", "12:00-14:00", "15:00-17:00" };
            List<Appointment> appointments = new List<Appointment>();

            while (true)
            {
                Console.WriteLine("\nMəlumatlarınızı daxil edin:");
                Console.Write("Ad: ");
                string name = Console.ReadLine();
                Console.Write("Soyad: ");
                string surname = Console.ReadLine();
                Console.Write("Email: ");
                string email = Console.ReadLine();
                Console.Write("Telefon: ");
                string phone = Console.ReadLine();
                User user = new User(name, surname, email, phone);

                Console.WriteLine("sobeni secin:");
                for (int i = 0; i < departments.Count; i++)
                {
                    Console.WriteLine((i + 1) + ". " + departments[i]);
                }

                Department department;
                try
                {
                    int choice = int.Parse(Console.ReadLine());
                    department = departments[choice - 1];
                }
                catch
                {
                    Console.WriteLine("Sehv secim etdiniz.");
                    continue;
                }

                Console.WriteLine("Hekimi secin:");
                for (int i = 0; i < department.Doctors.Count; i++)
                {
                    Console.WriteLine((i + 1) + ". " + department.Doctors[i]);
                }

                Doctor doctor;
                try
                {
                    int secim = int.Parse(Console.ReadLine());
                    doctor = department.Doctors[secim - 1];
                }
                catch
                {
                    Console.WriteLine("Sehv secim etdiniz.");
                    continue;
                }

                Console.Write("Tarixi yazın : ");
                string date = Console.ReadLine();

                int say = 0;
                for (int i = 0; i < slots.Length; i++)
                {
                    string status = "rezerv olunmayıb";

                    foreach (Appointment item in appointments)
                    {
                        if (item.Doctor == doctor && item.Date == date && item.TimeSlot == slots[i])
                        {
                            status = "rezerv olunub";
                            say++;
                        }
                    }

                    Console.WriteLine((i + 1) + ". " + slots[i] + " - " + status);
                }

                if (say == slots.Length)
                {
                    Console.WriteLine("Bu gün tam doludur, başqa tarix seçin.");
                    continue;
                }

                string secilenSaat = SaatSec(appointments, doctor, date, slots);
                appointments.Add(new Appointment(user, doctor, date, secilenSaat));  
                Console.WriteLine("Təşəkkürlər " + user + ", siz " + date + " tarixində saat " + secilenSaat + " üçün " + doctor.Name + " həkimin qəbuluna yazıldınız.");

                using (var fs = new FileStream("rezerv.txt", FileMode.Create, FileAccess.Write, FileShare.None))
    {
                using (StreamWriter writer = new StreamWriter(fs, Encoding.UTF8))
            {
                foreach (Appointment item in appointments)
                {
                    writer.WriteLine(item.ToString());
                }
            }
    }

            }
        }
    }
}