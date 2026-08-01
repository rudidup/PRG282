using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ProjectPRG282.dataLayer
{
    internal class fileHandler
    {
        /*
         * ok so just some general comments
         *  for some of the methods, i have added the message boxes to let the user know when something happended, since i am reusuing some of these methods 
         *  please just make it that the conformation boxes show only on the forms code page, so these conformation boxes doent show uo when the methods are reused
         *  like the update that uses the delete and add methods that curenctly have the conformation boxes for the respective actions 
         
         */

        public string dataRepository = @"members.txt";
        public string erroRepository = @"errors.txt";

        public fileHandler() { }

        public void fileExceptionHandling(Exception e)
        {
            try
            {
                FileStream fs1 = new FileStream(erroRepository, FileMode.OpenOrCreate);
                StreamWriter sw1 = new StreamWriter(fs1);

                sw1.Write(e.ToString());

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error when writing to the error file" + ex);
            }

        }

        public void fileAddingMemeber(int ID, int age, string name, string superPower, int examScore)
        {

            if (lookingForMember(ID) == null && ID != 1)
            {

                string rank = "";
                string threatLevel = "";


                if (examScore <= 40)
                {
                    rank = "C";
                    threatLevel = "Pop Quize";
                }
                else if (examScore > 40 && examScore < 60)
                {
                    rank = "B";
                    threatLevel = " Group Project Gone Wrong";
                }
                else if (examScore > 60 && examScore < 80)
                {
                    rank = "B";
                    threatLevel = "Midterm Madness";

                }
                else if (examScore > 80 && examScore <= 100)
                {
                    rank = "S";
                    threatLevel = "Finals Week";

                }
                else
                {
                    MessageBox.Show("Invalid Exam Score");
                }

                string writingValue = $"{ID};{age};{name};{superPower};{examScore};{rank};{threatLevel}";
                Console.WriteLine("created the writing value string");
                Console.WriteLine(writingValue);

                try
                {
                    if (!File.Exists(dataRepository))
                    {
                        File.Create(dataRepository).Close();
                        Console.WriteLine("created the data repository file");
                    }

                    FileStream fs2 = new FileStream(dataRepository, FileMode.Append);

                    StreamWriter sw2 = new StreamWriter(fs2);
                    Console.WriteLine("created filestream and streamwriter");

                    sw2.WriteLine(writingValue);

                    Console.WriteLine("wrote the value to the file");

                    sw2.Close();
                    fs2.Close();
                }
                catch (Exception ex)
                {
                    fileExceptionHandling(ex);
                    MessageBox.Show("An error occured");
                }
            }else
            {
                MessageBox.Show("A member already has that ID, please use another ID number");
            }

        }

        public string[] lookingForMember(int ID)//going to check that the record exits before trying to delete it 
        {
            string[] output = null;
            try
            {

                FileStream fs4 = new FileStream(dataRepository, FileMode.Open);
                using (StreamReader sr4 = new StreamReader(fs4))
                {
                    string line;

                    while ((line = sr4.ReadLine()) != null)
                    {
                        string[] fileContents = line.Split(';');
                        if (fileContents.Length == 7 || fileContents.Length ==5)
                        {
                            if (Convert.ToInt32(fileContents[0]) == ID)
                            {
                                output = fileContents;
                            }

                        }
                    }

                }
                fs4.Close();
            }
            catch (Exception ex)
            {
                fileExceptionHandling(ex);
            }

            return output;
        }

        public bool fileRemovingMemeber(int ID)
        {
            Console.WriteLine("Starting the remove member process");
            if (lookingForMember(ID) != null)
            {
                Console.WriteLine("found member");
                try
                {
                    List<string[]> fileContents = fileGettingMembers();

                    Console.WriteLine("Got the file contents");

                    string[] targetArray = lookingForMember(ID);

                    if (targetArray != null)
                    {
                        Console.WriteLine("Got the target array to remove");

                        // Find and remove all matching arrays (by content)
                        int removedCount = fileContents.RemoveAll(arr => arr.SequenceEqual(targetArray));

                        if (removedCount == 0)
                        {
                            Console.WriteLine("⚠ No matching array found to remove!");
                        }

                        FileStream fs6 = new FileStream(dataRepository, FileMode.Create);
                        StreamWriter sr6 = new StreamWriter(fs6);

                        Console.WriteLine("Created filestream and streamwriter for rewriting the file");

                        foreach (string[] writingArray in fileContents)
                        {
                            string line = string.Join(";", writingArray);
                            sr6.WriteLine(line);
                            Console.WriteLine(line);
                        }

                        Console.WriteLine("Rewrote the file without the deleted member");
                        sr6.Close();
                        fs6.Close();
                    }
                    else
                    {
                        MessageBox.Show("Members ID not found in data files!!");
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    fileExceptionHandling(ex);
                    return false;
                }
            }
            else
            {
                MessageBox.Show("Members ID not found in data files!!");
                return false;
            }
        }
        public bool fileUpdatingMember(int ID, string name, int age, string superPower, int examScore)
        {
            try
            {
                Console.WriteLine("Starting the update process");

                List<string[]> fileContents = fileGettingMembers();

                Console.WriteLine("Got the file contents");


                for (int i = 0; i < fileContents.Count; i++)
                {
                    string[] line = fileContents[i];
                    Console.WriteLine("Checking the IDs now");
                    Console.WriteLine(line[0]);
                    if (Convert.ToInt32(line[0]) == ID)
                    {
                        Console.WriteLine("Found the record to update");

                        fileRemovingMemeber(ID);
                        fileAddingMemeber(ID, age, name, superPower, examScore);
                        Console.WriteLine("Updated the record");
                        return true;

                    }
                }

                Console.WriteLine("going to create the file stream now");

                FileStream fs7 = new FileStream(dataRepository, FileMode.Open);
                StreamWriter sr7 = new StreamWriter(fs7);
                Console.WriteLine("Created the filestream and streamwriter");
                foreach (string[] record in fileContents)
                {
                    sr7.WriteLine(record);
                }
                Console.WriteLine("Wrote the updated records to the file");

                sr7.Close();
                fs7.Close();


            }
            catch (Exception ex)
            {
                fileExceptionHandling(ex);
                // Jason, please can you make sure that if they user has tried to update a users ID that a relevent message box is shown, as that would be like a primary key, so they cant update that 

            }
            return false;
        }
        public List<string[]> fileGettingMembers()
        {
            List<string[]> fileContents = new List<string[]>();
            try
            {
                FileStream fs8 = new FileStream(dataRepository, FileMode.Open);
                using (StreamReader sr8 = new StreamReader(fs8))
                {
                    string line;
                    while ((line = sr8.ReadLine()) != null)
                    {
                        string[] lineContents = line.Split(';');
                        fileContents.Add(lineContents);
                    }
                }
                fs8.Close();
            }
            catch (Exception ex)
            {
                fileExceptionHandling(ex);
            }

            return fileContents;
        }
        public static bool AreArraysEqual(string[] arr1, string[] arr2)
        {

            if (arr1.Length != arr2.Length)
            {
                return false;
            }
            for (int i = 0; i < arr1.Length; i++)
            {
                if (arr1[i] != arr2[i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}
