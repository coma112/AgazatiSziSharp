using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agazati {
    internal class Program {
        static void Main(string[] args) {
            Console.WriteLine(RandomMI());

            List<int> sequence = Fibonacci(7);
            List<int> modifiedSequence = PanikolAModell(sequence);

            Console.WriteLine(string.Join(", ", sequence));
            Console.WriteLine(string.Join(", ", modifiedSequence));
            Console.WriteLine(Eldont(modifiedSequence));

            List<(string, string, int)> adatok = ReadInput();

            Console.WriteLine(CountUniqueIDs(adatok));
            Console.WriteLine(string.Join(" ", GetMaxHoursStudent(adatok)));
        }

        static string RandomMI() {
            string[] models = { "chatgpt", "gemini", "deepseek", "copilot" };
            Random r = new Random();
            string randomNumber = Convert.ToString(r.Next(0, 1000));
            int zeroCount = 0;

            if (randomNumber.Length < 3) randomNumber = "0" + randomNumber;

            foreach (char i in randomNumber) {
                if (i == '0') zeroCount++;
            }

            return models[zeroCount].ToUpper();
        }

        static List<int> Fibonacci(int n) {
            List<int> sequence = new List<int> { 0, 1 };

            for (int i = 2; i < n; i++) {
                sequence.Add(sequence[i - 1] + sequence[i - 2]);
            }

            return sequence;
        }

        static List<int> PanikolAModell(List<int> sequence) {
            List<int> modified = new List<int> { };

            foreach (int i in sequence) {
                if (i % 2 == 0) modified.Add(i / 2);
                else modified.Add((i * 3) - 1);
            }

            return modified;
        }

        static bool Eldont(List<int> sequence) {
            for (int i = 0; i < sequence.Count - 1; i++) {
                int difference = sequence[i] - sequence[i + 1];

                if (difference > sequence.Count) return true;
            }

            return false;
        }

        static List<(string, string, int)> ReadInput() {
            var adatok = new List<(string, string, int)>();

            using (StreamReader reader = new StreamReader("stat.txt")) {
                string line = reader.ReadLine();

                for (int i = 0; i < int.Parse(line); i++) {
                    line = reader.ReadLine();
                    string[] parts = line.Split(' ');
                    string id = parts[0];
                    string model = parts[1];
                    int hour = Convert.ToInt32(parts[2]);

                    adatok.Add((id, model, hour));
                }
            }

            return adatok;
        }

        static int CountUniqueIDs(List<(string, string, int)> adatok) {
            var uniqueIds = new HashSet<string>();

            foreach (var (id, model, hour) in adatok) {
                if (!uniqueIds.Contains(id)) {
                    uniqueIds.Add(id);
                }
            }

            return uniqueIds.Count;
        }

        static (string, string, int) GetMaxHoursStudent(List<(string, string, int)> adatok) {
            var maxStudent = ("", "", 0);

            foreach (var (id, model, hour) in adatok) {
                if (hour > maxStudent.Item3) maxStudent = (id, model, hour);
            }

            return maxStudent;
        }
    }
}
