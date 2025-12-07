using System;
using System.Collections.Generic;
using System.Reflection;

namespace Odev09.ConsoleApp
{
    // 1.1. STRUCT: Öğrenci yapısı (Class değil, Struct)
    struct Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Gpa { get; set; }

        public Student(int id, string name, double gpa)
        {
            Id = id;
            Name = name;
            Gpa = gpa;
        }

        public override string ToString() => $"ID: {Id}, İsim: {Name}, Ort: {Gpa}";
    }

    // 1.4. CUSTOM ATTRIBUTE: Geliştirici bilgisini tutar
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    class DeveloperInfoAttribute : Attribute
    {
        public string DeveloperName { get; set; }
        public string Version { get; set; }
        public DeveloperInfoAttribute(string name, string version)
        {
            DeveloperName = name;
            Version = version;
        }
    }

    // Attribute kullanılan örnek sınıf
    [DeveloperInfo("Sibel", "v1.0")]
    class SampleClass
    {
        [DeveloperInfo("Sibel", "v1.1")]
        public void Calculate() { Console.WriteLine("Hesaplama yapıldı."); }

        public void OtherMethod() { }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // --- 1.1 Struct Testi ---
            Console.WriteLine("=== 1. STRUCT TESTİ ===");
            List<Student> students = new List<Student>
            {
                new Student(1, "Ali", 3.0),
                new Student(2, "Veli", 2.5),
                new Student(3, "Ayşe", 3.8)
            };
            foreach (var s in students) Console.WriteLine(s);

            // --- 1.2 Exception Testi ---
            Console.WriteLine("\n=== 2. EXCEPTION TESTİ ===");
            try
            {
                Console.Write("Bölünecek sayıyı gir: ");
                int s1 = int.Parse(Console.ReadLine());
                Console.Write("Bölen sayıyı gir: ");
                int s2 = int.Parse(Console.ReadLine());
                Console.WriteLine($"Sonuç: {s1 / s2}");
            }
            catch (DivideByZeroException) { Console.WriteLine("HATA: Sıfıra bölme yapılamaz!"); }
            catch (FormatException) { Console.WriteLine("HATA: Lütfen sadece sayı giriniz!"); }
            finally { Console.WriteLine(">> Finally bloğu çalıştı."); }

            // --- 1.3 Obsolete Testi ---
            Console.WriteLine("\n=== 3. OBSOLETE TESTİ ===");
            OldMethod(); // Uyarı verir ama çalışır

            // --- 1.4 Reflection Raporu ---
            Console.WriteLine("\n=== 4. REFLECTION RAPORU ===");
            Type type = typeof(SampleClass);
            Console.WriteLine($"Sınıf: {type.Name}");

            // Sınıf Attribute'unu oku
            var classAttrs = type.GetCustomAttributes(typeof(DeveloperInfoAttribute), false);
            foreach (DeveloperInfoAttribute attr in classAttrs)
                Console.WriteLine($" -> Sınıf Dev: {attr.DeveloperName} ({attr.Version})");

            // Metotları gez
            foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                Console.Write($"Metot: {method.Name}");
                var methodAttrs = method.GetCustomAttributes(typeof(DeveloperInfoAttribute), false);
                if (methodAttrs.Length > 0)
                {
                    foreach (DeveloperInfoAttribute attr in methodAttrs)
                        Console.WriteLine($" | Dev: {attr.DeveloperName} ({attr.Version})");
                }
                else
                {
                    Console.WriteLine(" | Attribute yok.");
                }
            }
            Console.ReadLine();
        }

        [Obsolete("Bu metot eski, yenisini kullanın.", false)]
        static void OldMethod() { Console.WriteLine("Eski metot çalıştı."); }
    }
}