using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
namespace SantasRoutePlanner
{
    internal class Program
    {
        // Create a structure to store the house data
        static void Main(string[] args)
        {
            StreamReader santa = new StreamReader("houseData.txt");

            // guidelines on how to get the data from the text file// you will need to replace this with your code for the task
            string file = santa.ReadToEnd();
            string[] lines = file.Split('\n');
            List<string> nice = removeNaughty(lines);

            StringBuilder visited = new StringBuilder();
            double distance = getDistance(nice[0], "a,0,0,0,0");
            for (int i = 0; i<nice.Count - 1; i++)
            {
                distance += getDistance(nice[i], nice[i + 1]);
                visited.Append(nice[i].Split(',')[0] + " ");
            }
            visited.Append(nice[nice.Count - 1].Split(',')[0]);
            distance += getDistance(nice[nice.Count - 1], "a,0,0,0,0");

            Console.WriteLine("Baseline score: " + Math.Round(distance, 2));
            Console.WriteLine($"The order was: {visited}");
            Console.WriteLine(" ");

            string last = "0,0,0,0,0,";
            string closest = findClosest(last, nice);
            visited.Clear();
            distance = getDistance(last, closest);
            last = closest;
            while (nice.Count > 0)
            {
                closest = findClosest(last, nice);
                visited.Append(closest.Split(",")[0] + " ");
                nice.Remove(closest);
                distance += getDistance(last, closest);
                last = closest;
            }
            distance += getDistance(last, "0,0,0,0");
            Console.WriteLine("Nearest neighbour score: " + Math.Round(distance, 2));
            Console.WriteLine($"The order was: {visited}");
            Console.WriteLine(" ");

            nice = removeNaughty(lines);
            last = "0,0,0,0,0,";
            closest = findClosest(last, nice);
            visited.Clear();
            distance = getDistance(last, closest);
            last = closest;
            int weight = 0;
            while (nice.Count > 0)
            {
                closest = findClosest(last, nice);
                visited.Append(closest.Split(",")[0] + " ");
                if (weight + Convert.ToInt32(closest.Split(",")[3]) > 100)
                {
                    distance += getDistance("0,0,0,0,0", last);
                    last = "0,0,0,0,0";
                    weight = 0;
                }
                weight += Convert.ToInt32(closest.Split(",")[3]);
                nice.Remove(closest);
                distance += getDistance(last, closest);
                last = closest;
            }
            distance += getDistance(last, "0,0,0,0");
            Console.WriteLine("Nearest neighbour score: " + Math.Round(distance, 2));
            Console.WriteLine($"The order was: {visited}");

            }

        static List<String> removeNaughty(string[] lines)
        {
            List<String> nice = new List<String>();
            foreach (string line in lines)
            {
                if (line.Split(',')[4].Trim() == "Nice")
                {
                    nice.Add(line);
                }
            }
            return nice;
        }

        static double getDistance(string line1, string line2)
        {
            int x1 = Convert.ToInt32(line1.Split(',')[1]);
            int y1 = Convert.ToInt32(line1.Split(',')[2]);
            int x2 = Convert.ToInt32(line2.Split(',')[1]);
            int y2 = Convert.ToInt32(line2.Split(',')[2]);

            double X = Math.Pow((x1 - x2), 2);
            double Y = Math.Pow((y1 - y2), 2);

            return Math.Sqrt(X + Y);
        }

        static string findClosest(string line, List<String> lines)
        {
            string closest = "";
            double distance = 10000000000;
            foreach (string l in lines)
            {
                if (getDistance(line, l) < distance)
                {
                    closest = l;
                    distance = getDistance(line, l);
                }
            }
            return closest;
        }
    }
}
 
 