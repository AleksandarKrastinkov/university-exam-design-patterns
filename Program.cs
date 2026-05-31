using UniversityExam.Arrival;
using UniversityExam.Institution;
using UniversityExam.Students;
using UniversityExam.Superpowers;

namespace UniversityExam;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        University university = University.Instance;
        Console.WriteLine($"=== Контролно в \"{university.Name}\" ===");
        Console.WriteLine();

        Student ivanBase = new Student("Иван", StudentType.Prodigy, new RunningAndJumping());
        IStudent ivan = new SuperConcentration(ivanBase);

        Student mariyaBase = new Student("Мария", StudentType.FitnessFreak, new Teleportation());
        IStudent mariya = new FastWriting(new Telepathy(mariyaBase));

        IStudent georgi = new Student("Георги", StudentType.Lucky, new SleepingOnBus());

        IStudent[] students = { ivan, mariya, georgi };
        foreach (IStudent student in students)
        {
            university.ConductExam(student);
        }

        Console.WriteLine("Контролното приключи. Успех на всички!");
    }
}
