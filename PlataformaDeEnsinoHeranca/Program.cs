using PlataformaDeEnsinoHeranca.Entities;
using System.Globalization;

namespace PlataformaDeEnsinoHeranca
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Lesson> lessons = new List<Lesson>();

            Console.Write("Quantas aulas tem o curso? ");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine();

            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine($"Dados da {i}a aula: ");
                Console.Write("Conteúdo ou tarefa (c/t)? ");
                char lessonType = char.Parse(Console.ReadLine());

                Console.Write("Título: ");
                string lessonTitle = Console.ReadLine();

                switch (lessonType)
                {
                    case 'c':
                        Console.Write("URL do vídeo: ");
                        string lessonURL = Console.ReadLine();

                        Console.Write("Duração em segundos: ");
                        int lessonDuration = int.Parse(Console.ReadLine());

                        lessons.Add(new VideoLesson { Title = lessonTitle, Url = lessonURL, Seconds = lessonDuration  });

                        break;

                    case 't':
                        Console.Write("Desrição: ");
                        string lessonDescription = Console.ReadLine();

                        Console.Write("Quantidade de questões: ");
                        int lessonCount = int.Parse(Console.ReadLine());

                        lessons.Add(new TaskLesson { Title = lessonDescription, Description = lessonDescription, QuestionCount = lessonCount });

                        break;
                }
                Console.WriteLine();
            }

            ShowReport(lessons);
        }

        static void ShowReport(List<Lesson> lessons)
        {
            double durationSum = 0;

            foreach (Lesson lesson in lessons)
            {
                durationSum += lesson.Duration();
            }

            Console.WriteLine($"DURAÇÃO TOTAL DO CURSO = {durationSum} segundos");
        }
    }
}