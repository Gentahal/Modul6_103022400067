using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Modul6_103022400067
{
    internal class SayaMusicTrack
    {
        private int id;
        public string title;
        private int playCount;

        public SayaMusicTrack(string title)
        {
            this.title = title;
            id = new Random().Next(10000, 99999);
            playCount = 0;

            Debug.Assert(title != null, "Title cannot be null");
            Debug.Assert(title.Length <= 200, "Title cannot lebih dari 200");
        }

        public void IncreasePlayCount(int count)
        {
            Debug.Assert(count > 0, "Play harus lebih dari 0");
            Debug.Assert(count <= 250000000, "Count to increase cannot be negative");

            try
            {
                checked
                {
                    this.playCount += count;
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Play count overflow occurred. Resetting play count to maximum value.");
                
            }
        }

        public int GetPlayCount
        {
            get { return playCount; }
        }

        public void PrintTrackDetails()
        {
            Console.WriteLine("Track ID: " + id);
            Console.WriteLine("Title: " + title);
            Console.WriteLine("Play Count: " + playCount);
        }
    }
}
