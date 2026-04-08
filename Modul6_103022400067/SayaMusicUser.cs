using System;
using System.Collections.Generic;
using System.Diagnostics;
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

            //Debug.Assert(title);
            Debug.Assert(username != null, "Username cannot be null");
            Debug.Assert(username.Length <= 100, "Username cannot lebih dari 100");
        }

        public int GetTotalPlayCount()
        {
            //int totalPlayCount = 0;

            //Console.WriteLine("Total play count for track: " + uploadedTracks.Count);

            return this.uploadedTracks.Count;
        }

        public void AddTrack(SayaMusicTrack track)
        {
            Debug.Assert(track != null, "Track cannot be null");
            if (track.GetPlayCount > int.MaxValue)
            {
                throw new ArgumentException("playcount melebihi batas");
            }
            uploadedTracks.Add(track);
            Console.WriteLine("Track '" + track.title + "' added to user: " + username);
        }

        public void printAllTracks()
        {
            Console.WriteLine("Tracks uploaded by user: " + username);

            int maks = uploadedTracks.Count > 8 ? 8 : uploadedTracks.Count;
            for (int i = 0; i < maks; i++)
            {
                uploadedTracks[i].PrintTrackDetails();
            }
        }
    }
}
