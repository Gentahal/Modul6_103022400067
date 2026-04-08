using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Modul6_103022400067
{
    internal class SayaMusicUser
    {
        private int id;
        string username;
        private List<SayaMusicTrack> uploadedTracks;

        public SayaMusicUser(string username)
        {
            this.username = username;
            id = RandomNumberGenerator.GetInt32(1, 1000);
            this.uploadedTracks = new List<SayaMusicTrack>();
        }

        public int GetTotalPlayCount()
        {
            //int totalPlayCount = 0;

            //Console.WriteLine("Total play count for track: " + uploadedTracks.Count);

            return this.uploadedTracks.Count;
        }

        public void AddTrack(SayaMusicTrack track)
        {
            uploadedTracks.Add(track);
            Console.WriteLine("Track '" + track.title + "' added to user: " + username);
        }

        public void printAllTracks()
        {
            Console.WriteLine("Tracks uploaded by user: " + username);
            foreach (var track in uploadedTracks)
            {
                Console.WriteLine(track);
            }
        }
    }
}
