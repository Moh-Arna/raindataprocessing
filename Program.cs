/*
* Programming 2 - Assignment 4 – Winter 2025
* Created by: Mohammad Arnaout, 2576053
* Tested by: Hamza
* Relationship: Relative
* Date: 4/8/2026
*
* Description: The goal of this program is to read 12 months of raw weather data (TBD)
*/

using System;
using System.IO;
using System.Text;
using System.Globalization;
using System.Collections.Generic;

namespace Asg4
{
    internal class Program
    {
        // Just an enum used to get any month we need easily
        enum Month
        {
            JANUARY, FEBRUARY, MARCH, APRIL, MAY, JUNE,
            JULY, AUGUST, SEPTEMBER, OCTOBER, NOVEMBER, DECEMBER
        }

        struct Weather
        {
            public double TotalRainfall; // total cm of rain for the month
            public double HighTemperature; // highest recorded temperature in Celsius
            public double LowTemperature; // lowest recorded temperature in Celsius
            public DateTime LastRecordedDay; // last day data was recorded in that month

            // Function for the average temperature for the month (high and lows)
            public double GetAverageTemperature()
            {
                return (HighTemperature + LowTemperature) / 2;
            }
        }

        /*
         * Main: It's the entry point of the program, this is where it starts. We use a try catch statement, and
         * declare the raw data array, it then creates the StringBuilder sb and file path, then calls all necessary
         * methods in order to process, build, display, and save the report.
         * Input: none
         * Output: none
         */
        static void Main(string[] args)
        {
            try
            {
                /*
                string[] rawData = // array that holds the 12 months of CSV weather data
                {
                    "100,-21,-37,2024-01-31",
                    "101,-19,-27,2024-02-28",
                    "40,8,-9,2024-03-29",
                    "87,15,-4,2024-04-30",
                    "120,20,4,2024-05-30",
                    "75,22,12,2024-06-29",
                    "90,31,19,2024-07-30",
                    "59,35,21,2024-08-29",
                    "79,26,9,2024-09-30",
                    "49,24,7,2024-10-31",
                    "74,7,-7,2024-11-29",
                    "65,-1,-19,2024-12-30"
                };
                */

                string[] rawData = ReadRawDataFromFile("rawData.txt");
                StringBuilder sb = new StringBuilder();
                string filePath = "../../../report.txt";

                List<Weather> weatherList = ProcessRawData(rawData);

                BuildHeader(sb);
                BuildMonthlyReport(weatherList, sb);
                BuildDetailedStats(weatherList, sb);
                
                DisplayReport(sb);
                WriteReportToFile(sb, filePath);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();

        }
        
        /*
         * ProcessRawData: Loops through each raw CSV string in the array,
         * calls ParseWeatherEntry on each one, and collects the resulting Weather structs into a list.
         * Input: rawData, which has a string array of 12 CSV weather strings.
         * Output: List<Weather> with one struct per month.
         */
        static List<Weather> ProcessRawData(string[] rawData)
        {
            List<Weather> weatherList = new List<Weather>(); // this will hold all the parsed Weather structs

            foreach (string entry in rawData) // go through every raw CSV string
            {
                Weather weatherEntry = ParseWeatherEntry(entry); // Parse this entry into a Weather struct
                weatherList.Add(weatherEntry); // add the struct to the list
            }

            return weatherList; // return the fully completed list
        }

        /*
         * ParseWeatherEntry: Splits one CSV string by commas, then parses each field (0,1,2) into the correct type.
         * It then validates the type, then completes a weather struct and returns it.
         * Input: entry, which is one CSV string.
         * Output: A filled weather struct.
         * Throws: Exception BUT it'll be via ValidateWeatherData and thru ParseWeatherEntry itself now.
         */
        static Weather ParseWeatherEntry(string entry)
        {
            string[] parts = entry.Split(','); // split the CSV string by commas.

            if (!double.TryParse(parts[0], out double rainfall))
                throw new Exception("Invalid rainfall value: " + parts[0]); // parse rainfall as double

            if (!double.TryParse(parts[1], out double highTemp))
                throw new Exception("Invalid high temperature value: " + parts[1]); // parse highTemp as double

            if (!double.TryParse(parts[2], out double lowTemp))
                throw new Exception("Invalid low temperature value: " + parts[2]); // parse lowTemp as double

            if (!DateTime.TryParseExact(parts[3].Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lastDay))
                throw new Exception("Invalid date value: " + parts[3]); // parse the date using canadian format


            ValidateWeatherData(rainfall, highTemp, lowTemp); // check the data is valid before storing

            Weather weatherEntry; // declare the new weather struct
            weatherEntry.TotalRainfall = rainfall; // assign rainfall
            weatherEntry.HighTemperature = highTemp; // assign highest temperature
            weatherEntry.LowTemperature = lowTemp; // assign lowest temperature
            weatherEntry.LastRecordedDay = lastDay; // assign the last recorded day

            return weatherEntry; // return the filled struct
        }

        /*
         * ValidateWeatherData: Checks that rainfall isnt negative, and checks that
         * lowTemp is not higher than the highTemp.
         * Input: rainfall, a double. highTemp, a double. lowTemp, a double.
         * Output: none (void)
         * Throws: Exception with a message if either if statement is not respected.
         */
        static void ValidateWeatherData(double rainfall, double highTemp, double lowTemp)
        {
            if (rainfall < 0) // if statement to check for if rainfall is negative
            {
                throw new Exception("Rainfall cannot be negative.");
            }

            if (lowTemp > highTemp) // if statemenet to check if lowTemp is higher than highTemp
            {
                throw new Exception("Lowest temp cannot be higher than the highest temp");
            }
        }

        /*
         * BuildHeader: Appends the report's header section to the StringBuilder.
         * It includes the Assignment title, the generation timestamp (in CA format), and a note about the units used.
         * Input: sb, which is the StringBuilder.
         * Output: none (void)
         */ 
        static void BuildHeader(StringBuilder sb)
        {
            CultureInfo caCulture = new CultureInfo("en-CA"); // use Canadian culture for date formatting

            sb.AppendLine("************************************");
            sb.AppendLine("Assignment 4 - Programming 2 - Winter 2026");
            sb.AppendLine("Report generated on " +
                DateTime.Now.ToString("dddd, MMMM dd, yyyy h:mm:ss tt", caCulture) + // full date and time, Canadian format
                " by Mohammad Arnaout, 2576053");
            sb.AppendLine("Note rainfall is in cm and temperature is in Celsius.");
            sb.AppendLine("************************************");
            sb.AppendLine(); // blank line before table
        }

        /*
         * BuildMonthlyReport: Appends the column headers and one formatted row per month to the StringBuilder.
         * It uses the Month enum to get month names, and calls GetAverageTemperature() on each struct.
         * Input: weatherList, which is the list of all 12 weather structs. sb, which is the StringBuilder.
         * Output: none (void)
         */
        static void BuildMonthlyReport(List<Weather> weatherList, StringBuilder sb)
        {
            // Append the column header, with padding so they line up properly.
            sb.AppendLine(string.Format("{0,-12} {1,-16} {2,-14} {3,-13} {4,-14} {5}",
            "Month", "Total Rainfall", "Highest Temp", "Lowest Temp",
            "Average Temp", "Last Recorded Day"));

            for (int i = 0; i < weatherList.Count; i++) // loop through all the 12 months
            {
                Month monthName = (Month)i; // cast index to Month enum for the name
                Weather weatherEntry = weatherList[i]; // get the Weather struct for this month
                double avgTemp = weatherEntry.GetAverageTemperature(); // calculate average temperature
                string lastDay = weatherEntry.LastRecordedDay.ToString("MMMM dd, yyyy", CultureInfo.InvariantCulture); // format date as "January 31, 2024"

                // append one formatted row with all values aligned in columns
                sb.AppendLine(string.Format("{0,-12} {1,-16} {2,-14} {3,-13} {4,-14:F2} {5}",
                monthName + ":", weatherEntry.TotalRainfall, weatherEntry.HighTemperature,
                weatherEntry.LowTemperature, avgTemp, lastDay));
            }

            sb.AppendLine(); // blank line after table
        }

        /*
         * BuildDetailedStats: Calculates and appends the yearly summary statistics to the StringBuilder.
         * They are the total rainfall, average rainfall, highest and lowest temp for the year (and which month), and the overall
         * average of all monthly average temperatures.
         * Input: weatherList, which is the list with all 12 weather structs. sb, which is the StringBuilder.
         * Output: none (void)
         */
        static void BuildDetailedStats(List<Weather> weatherList, StringBuilder sb)
        {
            sb.AppendLine("Detailed Statistics:");
            sb.AppendLine();

            // total and average rain fall
            double totalRainfall = 0; // accumulator for total rainfall
            foreach (Weather weatherEntry in weatherList)
            {
                totalRainfall += weatherEntry.TotalRainfall;  // add each month's rainfall
            }
            double averageRainfall = totalRainfall / 12; // divide by 12 months for the average
            sb.AppendLine(string.Format("{0,-56} {1:F2} cm", "The total rainfall for the year:", totalRainfall));
            sb.AppendLine();
            sb.AppendLine(string.Format("{0,-56} {1:F2} cm", "The average monthly rainfall:", averageRainfall));
            sb.AppendLine();

            // highest temp for the year
            double highestTemp = weatherList[0].HighTemperature; // start with January as the baseline
            Month highestMonth = Month.JANUARY;  // track which month had the highest temp

            for (int i = 1; i < weatherList.Count; i++) // loop from February onward
            {
                if (weatherList[i].HighTemperature > highestTemp) // found a new highest temp
                {
                    highestTemp = weatherList[i].HighTemperature; // update the highest value
                    highestMonth = (Month)i; // update the month
                }
            }

            sb.AppendLine(string.Format("{0,-56} {1:F2} Celsius in {2}",
            "The highest temperatures for the year:", highestTemp, highestMonth));
            sb.AppendLine();

            // lowest temp for the year
            double lowestTemp = weatherList[0].LowTemperature; // start with January as the baseline
            Month lowestMonth = Month.JANUARY; // track which month had the lowest temp

            for (int i = 1; i < weatherList.Count; i++)  // loop from February onward
            {
                if (weatherList[i].LowTemperature < lowestTemp) // found a new lowest temp
                {
                    lowestTemp = weatherList[i].LowTemperature; // update the lowest value
                    lowestMonth = (Month)i; // update the month
                }
            }
            sb.AppendLine(string.Format("{0,-56} {1:F2} Celsius in {2}",
            "The lowest temperatures for the year:", lowestTemp, lowestMonth));
            sb.AppendLine();

            // average of all monthly average temperatures
            double totalAvrg = 0; // accumulator for sum of monthly averages
            foreach (Weather weatherEntry in weatherList)
            {
                totalAvrg += weatherEntry.GetAverageTemperature(); // add each month's average
            }
            double overallAvrg = totalAvrg / weatherList.Count; // Im not sure if using a magic number here would change anything because in the end there'll always be 12 months but yeah, we divide for the overall average
            sb.AppendLine(string.Format("{0,-56} {1:F3} Celsius",
            "The average of all the monthly average temperatures:", overallAvrg));
        }

        /*
         * DisplayReport: Converts the StringBuilder sb into a string and prints it to the console all at once.
         * Input: sb, which is the StringBuilder.
         * Output: none (void)
         */
        static void DisplayReport(StringBuilder sb)
        {
            Console.WriteLine(sb.ToString());
        }

        /*
         * WriteReportToFile: Writes the contents of the StringBuilder to a text file at the given path.
         * It uses StreamWriter without the using keyword. Has a try-catch for file errors.
         * Input: sb, which is the StringBuilder. filePath, which is just a string to let us know where the file path is.
         * Output: none (void)
         */
        static void WriteReportToFile(StringBuilder sb, string filePath)
        {

            try
            {
                StreamWriter writer = new StreamWriter(filePath); // open the file for writing (no using keyword)
                writer.Write(sb.ToString()); // write the entire report string to the file
                writer.Flush(); // make sure all data is pushed to disk
                writer.Close(); // close the file when done
                Console.WriteLine("Report saved to " + filePath); // confirm the success to the user
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error writing to file: " + ex.Message); // show error if the file writing fails
            }

        }

        /*
         * ReadRawDataFromFile: Reads rawData.txt line by line using a
         * StreamReader (no using keyword) and returns the lines as a
         * string array. Has its own try-catch for file errors.
         * Input: filePath, which is the path to rawData.txt
         * Output: string[] where each element is one line from the file.
         */
        static string[] ReadRawDataFromFile(string filePath)
        {
            List<string> lines = new List<string>(); // will collect lines from the file

            try
            {
                StreamReader reader = new StreamReader(filePath); // open the file for reading (no using keyword)

                while (!reader.EndOfStream)  // keep reading until the end of the file
                {
                    string line = reader.ReadLine(); // read one line at a time

                    if (!string.IsNullOrWhiteSpace(line)) // skip empty or blank lines
                    {
                        lines.Add(line.Trim());  // add the cleaned line to the list
                    }
                }

                reader.Close(); // close the file when done
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading file: " + ex.Message); // print error if file reading fails
            }

            return lines.ToArray(); // convert list to array and return
        }
    }
}
