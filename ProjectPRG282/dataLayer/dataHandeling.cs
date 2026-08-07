using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectPRG282.dataLayer;

namespace ProjectPRG282.dataLayer
{
    internal class dataHandeling
    {
        public dataHandeling() { }

        public string[] totalAverages()
        {

            string[] totalAverages = new string[3];

            fileHandler handler = new fileHandler();

            List<string[]> fileContents = handler.fileGettingMembers();

            string totalNumHeros = fileContents.Count + "";

            int avgAge = 0;
            int avgExamScore = 0;

            foreach (string[] member in fileContents)
            {
                int age = int.Parse(member[1]);
                avgAge += age;

                int examScore = int.Parse(member[4]);
                avgExamScore += examScore;
            }

            avgAge = avgAge / fileContents.Count;

            string avgerageAge = avgAge + "";    

            avgExamScore = avgExamScore / fileContents.Count;   

            string averageExamScore = avgExamScore + "";   

            totalAverages[0] = totalNumHeros;
            totalAverages[1] = avgerageAge;
            totalAverages[2] = averageExamScore;


            return totalAverages;
        }

        public string[] herosRankings()
        {
            string[] output = new string[5];

            fileHandler handler = new fileHandler();

            List<string[]> fileContents = handler.fileGettingMembers();

            int sRank=0;
            int aRank=0;
            int bRank = 0;
            int cRank = 0;
            int nonRanked = 0;


            foreach (var item in fileContents)
            {
                if(item.Length == 7)
                {
                    if (item[5] == "S")
                    {
                        sRank += 1;
                    } else if (item[5] == "A")
                    {
                        aRank+= 1;
                    }
                    else if (item[5] == "B")
                    {
                        bRank+= 1;  
                    }
                    else if (item[5] == "C")
                    {
                        cRank+= 1;  
                    }
                    else
                    {
                        nonRanked += 1;
                    }
                }
            }
            output[0] = sRank +"";
            output[1] = aRank + "";
            output[2] = bRank + "";
            output[3] = cRank + "";
            output[4] = nonRanked + "";

            return output;
        }


    }
}
