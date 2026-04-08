using System;
using System.Collections.Generic;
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
        }

        public void IncreasePlayCount(int count) {
            this.playCount += count;
        }

        public void PrintTrackDetails()
        {
            Console.WriteLine("Track ID: " + id);
            Console.WriteLine("Title: " + title);
            Console.WriteLine("Play Count: " + playCount);
        }
    }
}
