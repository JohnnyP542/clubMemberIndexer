using System;

namespace clubMemberIndexer
{

    class ClubMembers
    {
        public const int Size = 15; 
        private string[] Members = new string[Size];

        public string ClubType { get; set; }
        public string ClubLocation { get; set; }
        public string MeetingDate { get; set; }

        public ClubMembers()
        {
            ClubType = "";
            ClubLocation = "";
            MeetingDate = "";
            for (int i = 0; i < Size; i++)
            {
                Members[i] = ""; 
            }
        }

        public string this[int index]
        {
            get
            {
                if (index >= 0 && index < Size)
                    return Members[index];
                else
                    throw new IndexOutOfRangeException("Invalid member index");
            }
            set
            {
                if (index >= 0 && index < Size)
                    Members[index] = value;
                else
                    throw new IndexOutOfRangeException("Invalid member index");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {

            ClubMembers myClub = new ClubMembers();


            myClub[0] = "Dwayne Johnson";
            myClub[1] = "Dax Shepherd";
            myClub[2] = "Charles Entertainment Cheese";


            myClub.ClubType = "Book Club";
            myClub.ClubLocation = "Community Learning Center";
            myClub.MeetingDate = "Monday at 7:30 PM";


            Console.WriteLine($"Club Type: {myClub.ClubType}");
            Console.WriteLine($"Club Location: {myClub.ClubLocation}");
            Console.WriteLine($"Meeting Date: {myClub.MeetingDate}\n");

            Console.WriteLine("Club Members:");
            for (int i = 0; i < ClubMembers.Size; i++)
            {
                if (!string.IsNullOrEmpty(myClub[i]))
                {
                    Console.WriteLine($"Member {i + 1}: {myClub[i]}");
                }
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}