namespace Ipg203
{
    using System;
    using System.Collections.Generic;

    // Part 1: Abstraction
    public interface IBook
    {
        void DisplayInfo();
    }

    public abstract class LibraryMember
    {
        public string Name { get; set; }
        public int MemberId { get; set; }
        public abstract void ShowMemberInfo();
    }

    // Part 2: Inheritance & Polymorphism
    public class StudentMember : LibraryMember
    {
        public override void ShowMemberInfo()
        {
            Console.WriteLine($"Student - Name: {Name}, ID: {MemberId}");
        }
    }
    public class TeacherMember : LibraryMember
    {
        public override void ShowMemberInfo()
        {
            Console.WriteLine($"Teacher - Name: {Name}, ID: {MemberId}");
        }
    }
    public class ExternalMember : LibraryMember
    {
        public override void ShowMemberInfo()
        {
            Console.WriteLine($"External Member - Name: {Name}, ID: {MemberId}");
        }
    }

    // Part 3: Encapsulation
    public class Book : IBook
    {
        private string title;
        private string author;
        private int copies;
        public string Title { get { return title; } set { title = value; } }
        public string Author { get { return author; } set { author = value; } }
        public int Copies { get { return copies; } private set { copies = value; } }

        public Book(string title, string author, int copies = 1)
        {
            Title = title;
            Author = author;
            Copies = copies;
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Book: {Title}, Author: {Author}, Copies: {Copies}");
        }
    }

    // Part 4: Delegates & Events
    public delegate void BorrowLimitReachedHandler(object sender, EventArgs e);

    public class BorrowManager
    {
        public event BorrowLimitReachedHandler BorrowLimitReached;
        private int borrowCount = 0;
        private const int maxBorrows = 5;

        public void BorrowBook()
        {
            borrowCount++;
            Console.WriteLine($"Book borrowed. Total borrows: {borrowCount}");
            if (borrowCount >= maxBorrows)
            {
                BorrowLimitReached?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    // Part 5: Static Classes & Members
    public static class Validator
    {
        public static bool IsValidName(string name) => !string.IsNullOrWhiteSpace(name);
    }

    public class MemberCounter
    {
        public static int TotalMembers { get; private set; } = 0;

        public static void MemberAdded() => TotalMembers++;
    }

    // Main Program
    class Program
    {
        static void Main(string[] args)
        {
            // Create members and count them
            List<LibraryMember> members = new List<LibraryMember>
        {
            new StudentMember { Name = "Sarah", MemberId = 1 },
            new TeacherMember { Name = "Dr. Eyad", MemberId = 2 },
            new ExternalMember { Name = "Khaled", MemberId = 3 }
        };
            foreach (var member in members)
            {
                member.ShowMemberInfo();
                MemberCounter.MemberAdded();
            }
            // Create a book and display details
            Book book = new Book("C# Programming", "Mahmoud Youssef", 3);
            book.DisplayInfo();
            // Test events and delegates
            BorrowManager manager = new BorrowManager();
            manager.BorrowLimitReached += (sender, e) =>
            {
                Console.WriteLine("Reached maximum borrow limit!");
            };
            for (int i = 0; i < 6; i++)
                manager.BorrowBook();
            // Display static property and validation result
            Console.WriteLine("Total registered members: " + MemberCounter.TotalMembers);
            Console.WriteLine("Is the first member's name valid? " + Validator.IsValidName(members[0].Name));
        }
    }


}

