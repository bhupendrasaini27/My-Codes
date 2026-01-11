using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Serialization.Formatters;

class Program
{
    static void Main()
    {
        Random rng = new Random();

        Console.WriteLine("Enter number of spins to be played:");

        int NumberOfSpins = int.Parse(Console.ReadLine());
        int hnsPayout = 0;
        int totalCorCount = 0;
        int hnsHitCount = 0;
        int blackoutCount = 0;

        for (int sim = 0; sim < NumberOfSpins; sim++)
        {


            string[] Reel0 = { "low_3", "low_1", "cor", "cor", "cor", "low_4", "low_4", "med_2", "med_2", "low_3", "cor", "high_1", "high_1", "high_1", "low_5", "low_3", "med_2", "low_5", "low_1", "low_2", "cor", "cor", "cor", "low_2", "low_4", "low_3", "low_2", "high_1", "high_1", "high_1", "cor", "low_4", "low_3", "low_5", "high_1", "low_5", "low_3", "med_2", "low_5", "low_5", "low_3", "low_1", "cor", "high_1", "high_1", "high_1", "cor", "low_2", "low_5", "cor", "low_1", "low_2", "low_5", "cor", "low_1", "low_2", "cor", "low_4", "low_3", "low_4", "low_1", "low_5", "cor", "high_2", "high_2", "high_2", "low_4", "cor", "low_2", "low_2", "med_2", "cor", "med_1", "med_1", "high_1", "high_1", "low_2", "wild_1", "low_4", "low_1" };
            string[] Reel1 = { "low_3", "med_2", "low_5", "low_3", "cor", "cor", "low_5", "low_4", "med_1", "high_2", "high_2", "high_2", "low_2", "low_3", "med_1", "med_2", "cor", "low_1", "low_3", "low_5", "high_1", "high_1", "high_1", "low_1", "med_2", "cor", "low_2", "high_2", "high_2", "high_2", "low_1", "cor", "cor", "cor", "low_4", "low_4", "low_3", "high_1", "high_1", "high_1", "med_1", "low_2", "low_5", "low_2", "cor", "low_3", "low_4", "low_4", "low_1", "low_1", "cor", "low_5", "low_2", "low_5", "low_5", "low_3", "low_4", "low_4", "low_1", "low_5", "low_3", "low_2", "low_2", "med_2", "low_1", "high_1", "high_1", "high_1", "cor", "low_5", "low_5", "wild_1", "low_5", "low_3", "low_2", "low_2", "med_2", "low_1", "low_5", "low_3" };
            string[] Reel2 = { "high_1", "high_1", "high_1", "low_4", "cor", "low_3", "low_1", "low_2", "low_1", "low_5", "low_2", "cor", "cor", "low_3", "low_5", "med_2", "low_5", "high_2", "high_2", "low_5", "med_1", "low_1", "wild_1", "low_5", "low_1", "med_2", "med_1", "med_2", "cor", "cor", "cor", "med_1", "high_2", "high_2", "high_2", "low_2", "low_5", "low_3", "cor", "low_1", "low_5", "high_1", "high_1", "high_1", "med_1", "cor", "cor", "cor", "cor", "med_1", "med_1", "low_5", "med_2", "low_2", "low_2", "low_3", "low_3", "low_2", "low_5", "low_5", "cor", "low_5", "low_5", "wild_1", "low_5", "low_4", "high_1", "high_1", "high_1", "low_4", "cor", "cor", "cor", "low_4", "low_3", "low_2", "low_2", "low_5", "low_5", "low_1" };
            string[] Reel3 = { "high_1", "high_1", "high_1", "cor", "med_1", "med_2", "low_5", "low_1", "high_2", "high_2", "med_1", "low_2", "low_2", "cor", "high_1", "high_1", "high_1", "low_4", "low_4", "low_3", "low_3", "low_1", "low_5", "cor", "high_2", "high_2", "high_2", "low_2", "low_2", "low_3", "med_1", "med_2", "high_2", "high_2", "high_2", "low_3", "low_4", "low_1", "low_5", "cor", "low_5", "low_4", "low_4", "low_3", "cor", "med_2", "low_2", "low_5", "low_4", "low_4", "low_3", "med_2", "low_1", "cor", "cor", "low_5", "med_2", "high_2", "high_2", "high_2", "low_3", "wild_1", "low_2", "cor", "low_1", "high_1", "high_1", "high_1", "high_1", "low_3", "low_4", "low_4", "low_3", "low_2", "cor", "cor", "cor", "low_4", "low_2", "low_3" };
            string[] Reel4 = { "low_1", "low_4", "cor", "low_3", "med_2", "low_5", "low_2", "low_1", "cor", "cor", "cor", "low_4", "high_2", "high_2", "high_2", "med_2", "low_5", "cor", "low_3", "low_4", "high_1", "high_1", "high_1", "low_2", "cor", "cor", "cor", "low_1", "med_1", "low_3", "high_2", "high_2", "high_2", "low_3", "med_1", "wild_1", "low_5", "low_5", "low_5", "high_2", "high_2", "high_2", "low_3", "low_3", "low_2", "low_5", "cor", "low_3", "med_2", "low_3", "low_2", "low_5", "med_1", "cor", "med_1", "low_4", "high_1", "high_1", "high_1", "low_1", "low_4", "low_5", "low_5", "low_1", "high_1", "high_1", "high_1", "low_3", "low_5", "cor", "low_1", "high_1", "high_1", "high_1", "low_3", "cor", "low_2", "low_2", "low_1", "low_4" };



            dynamic[,] currentWindow = new dynamic[3, 5];

          

# region Generating window
            string[] reelGen(string[] ReelIndex)
            {


                int Reel_rng = rng.Next(0, ReelIndex.Length);

                int A = (Reel_rng - 1 + ReelIndex.Length) % ReelIndex.Length;
                int B = Reel_rng;
                int C = (Reel_rng + 1) % ReelIndex.Length;

                string[] windowReel = [ReelIndex[A], ReelIndex[B], ReelIndex[C]];


                return windowReel;
            }


            string[] currentReel = reelGen(Reel0);
            currentWindow[0, 0] = currentReel[0];
            currentWindow[1, 0] = currentReel[1];
            currentWindow[2, 0] = currentReel[2];

            currentReel = reelGen(Reel1);
            currentWindow[0, 1] = currentReel[0];
            currentWindow[1, 1] = currentReel[1];
            currentWindow[2, 1] = currentReel[2];

            currentReel = reelGen(Reel2);
            currentWindow[0, 2] = currentReel[0];
            currentWindow[1, 2] = currentReel[1];
            currentWindow[2, 2] = currentReel[2];

            currentReel = reelGen(Reel3);
            currentWindow[0, 3] = currentReel[0];
            currentWindow[1, 3] = currentReel[1];
            currentWindow[2, 3] = currentReel[2];

            currentReel = reelGen(Reel4);
            currentWindow[0, 4] = currentReel[0];
            currentWindow[1, 4] = currentReel[1];
            currentWindow[2, 4] = currentReel[2];

            #endregion



            int[] yesWeights = { 0, 0, 0, 0, 0, 0, 200, 150, 100, 100, 50, 15, 15, 15, 15 };
            int[] noWeights = { 0, 0, 0, 0, 0, 0, 800, 850, 900, 900, 950, 985, 985, 985, 985 };

            int[] prizes = new int[] { 250, 200, 100, 50, 20, 15, 10, 5, 4, 3, 2, 1 };
            int[] prizes_wt = new int[] { 2, 7, 56, 40, 650, 200, 500, 650, 950, 1215, 2030, 3700 };

            int lockedCor = symbolCount("cor");


            int currentSpinWIN = 0;

            #region Hns
            if (lockedCor > 5)
            {
                // Assigning prizes to  Base game CORs
                for (int row = 0; row < 3; row++)
                {
                    for (int reel = 0; reel < 5; reel++)
                    {
                        if (currentWindow[row, reel] == "cor")
                        {
                            currentWindow[row, reel] = prizes[pickIndex(prizes_wt)];
                            currentSpinWIN += prizes[pickIndex(prizes_wt)];
                        }
                    }
                }



                hnsHitCount++;

                int hsSpinLeft = 3;
                while (hsSpinLeft > 0)
                {
                    if (lockedCor ==15)
                    {
                        break;
                    }
                    hsSpinLeft--;

                    int[] corLand = new int[] { yesWeights[lockedCor], noWeights[lockedCor] };
                  
                    for (int row = 0; row < 3; row++)
                    {
                        for (int reel = 0; reel < 5; reel++)
                        {
                            if (currentWindow[row, reel] is string)
                            {
                                    if (pickIndex(corLand) == 0)
                                    {
                                        currentWindow[row, reel] = prizes[pickIndex(prizes_wt)];
                                        currentSpinWIN += prizes[pickIndex(prizes_wt)];
                                        lockedCor++;
                                     
                                        hsSpinLeft = 3;
                                    }
                            }

                        }
                    }



                }

                totalCorCount += lockedCor;

            }


            if (lockedCor == 15)
            {
                blackoutCount++;
            }

            hnsPayout += currentSpinWIN;
            



#endregion

            Array.Clear(currentWindow, 0, currentWindow.Length);

            #region Functions used in code
            // Function to decide which element to be picked according to weight table
            int pickIndex(int[] weightTable)
            {
                int totalWeight = 0;

                for (int i = 0; i < weightTable.Length; i++)
                {
                    totalWeight += weightTable[i];
                }


                int randomNum = rng.Next(1, totalWeight + 1);
                int cumulWt = 0;
                int indexToPick = 0;

                for (int j = 0; j < weightTable.Length; j++)
                {
                    cumulWt += weightTable[j];
                    if (randomNum <= cumulWt)
                    {
                        indexToPick = j;
                        break;
                    }

                }

                return indexToPick;

            }


            // Function to count any symbol in  winodw
            int symbolCount(string x)
            {
                int count = 0;
                for (int row = 0; row < 3; row++)
                {
                    for (int reel = 0; reel < 5; reel++)
                    {
                        if (currentWindow[row, reel] is string)
                        {
                            if (currentWindow[row, reel] == x)
                            {
                                count++;
                            }
                        }


                    }
                }


                return count;
            }

            #endregion




        }

        Console.WriteLine("Simulations played:    " + NumberOfSpins);
        Console.WriteLine( "Total coinout:  " + hnsPayout);
        Console.WriteLine( "Total cor count:  " + totalCorCount);
        Console.WriteLine( "TotalHnS Hits:    " + hnsHitCount);
        Console.WriteLine( "Grand Hits:   " + blackoutCount);


        Console.WriteLine( "HnS Hit Freq:   " + NumberOfSpins/ hnsHitCount);
        Console.WriteLine( "Avg Num of Cor:   " + totalCorCount / hnsHitCount);
        Console.WriteLine( "Avg Pay Amount:   " + hnsPayout / hnsHitCount);




      




    }



}