namespace SantasRoutePlanner
{
    internal class Program
    {
        // Create a structure to store the house data

        static void Main(string[] args)
        {
            StreamReader santa = new StreamReader("houseData.txt");

            // guidelines on how to get the data from the text file
            // you will need to replace this with your code for the task
            string line = santa.ReadLine();
            string[] lineDataSplit = line.Split(','); // creates an array by splitting the line by ,
            Console.WriteLine(lineDataSplit[0]); // oututs the first value of the line
            //

        }
    }
}
