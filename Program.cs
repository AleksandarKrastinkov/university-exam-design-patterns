using UniversityExam.Arrival;
using UniversityExam.Institution;
using UniversityExam.Students;
using UniversityExam.Superpowers;

namespace UniversityExam;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        University university = University.Instance;
        Console.WriteLine($"=== Контролно в \"{university.Name}\" ===");
        Console.WriteLine();

        IStudent ivan = new SuperConcentration(
            new Prodigy("Иван", new RunningAndJumping()));

        IStudent mariya = new FastWriting(
            new Telepathy(
                new FitnessFreak("Мария", new Teleportation())));

        IStudent georgi = new LuckyStudent("Георги", new SleepingOnBus());

        IStudent[] students = { ivan, mariya, georgi };
        foreach (IStudent student in students)
        {
            university.ConductExam(student);
        }

        Console.WriteLine("Контролното приключи. Успех на всички!");
    }
}
