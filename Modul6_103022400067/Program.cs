using Modul6_103022400067;
using System;

class Program
{
    static void Main(string[] args)
    {

        SayaMusicUser user1 = new SayaMusicUser("Genta Halilintar");
        SayaMusicTrack track1 = new SayaMusicTrack("Lagi Syantik");
        SayaMusicTrack track2 = new SayaMusicTrack("Sayang");
        SayaMusicTrack track3 = new SayaMusicTrack("Cinta Luar Biasa");
        SayaMusicTrack track4 = new SayaMusicTrack("Halu");
        SayaMusicTrack track5 = new SayaMusicTrack("Sakitnya Tuh Disini");
        SayaMusicTrack track6 = new SayaMusicTrack("Pura Pura Lupa");
        SayaMusicTrack track7 = new SayaMusicTrack("Bagaikan Langit");
        SayaMusicTrack track8 = new SayaMusicTrack("Kangen");
        SayaMusicTrack track9 = new SayaMusicTrack("Bertaut");
        SayaMusicTrack track10 = new SayaMusicTrack("Cinta Dalam Hati");

        user1.printAllTracks();
        user1.AddTrack(track1);
        user1.AddTrack(track2);
        user1.AddTrack(track3);
        user1.AddTrack(track4);
        user1.AddTrack(track5);
        user1.AddTrack(track6);
        user1.AddTrack(track7);
        user1.AddTrack(track8);
        user1.AddTrack(track9);
        user1.AddTrack(track10);

        for (int i = 0; i < 300; i++)
        {
            track1.IncreasePlayCount(100000000);
            track2.IncreasePlayCount(100000000);
            track3.IncreasePlayCount(100000000);
            track4.IncreasePlayCount(100000000);
            track5.IncreasePlayCount(100000000);
            track6.IncreasePlayCount(100000);
            track7.IncreasePlayCount(100000);
            track8.IncreasePlayCount(100000);
            track9.IncreasePlayCount(100000);
            track10.IncreasePlayCount(100000);
        }

        user1.printAllTracks();

    }
}