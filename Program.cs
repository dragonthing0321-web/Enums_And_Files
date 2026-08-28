using System;
using System.IO;

namespace Enums_And_Files
{
    // Enum for the months of the year
    enum Months
    {
        January = 1,
        February,
        March,
        April,
        May,
        June,
        July,
        August,
        September,
        October,
        November,
        December
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // Get the integer value of the month of March from the Months enum
            int myBirthMonth = (int)Months.March;
            int myBirthDay = 21;
            int myBirthYear = 2009;

            // Create a string that contains the birthday information

            string myBirthDate = $"My birthday is on {myBirthMonth}/{myBirthDay}/{myBirthYear}";

            // Write the birthday information to a file and read it back

            File.WriteAllText("myFile.txt", "This is a file for my birthday.\n");
            Console.WriteLine(File.ReadAllText("myFile.txt"));

            // Append more text to the file and read it back

            File.AppendAllText("myFile.txt", "More text was added to the file.\n");
            Console.WriteLine(File.ReadAllText("myFile.txt"));

            // Check if the file exists, if not create it, if it does exist, replace it with a backup file

            if (!File.Exists("newFile.txt"))
            {
                File.Copy("myFile.txt", "newFile.txt");
            }
            else
            {
                File.Replace("newfile.txt", "myFile.txt", "backupFile.txt");
            }

            // Append the birthday information to the new file and read it back

            File.AppendAllText("newFile.txt", myBirthDate);
            Console.WriteLine(File.ReadAllText("newFile.txt"));
        }
    }
}


