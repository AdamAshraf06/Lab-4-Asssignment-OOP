// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;

public class Member
{
    private string Name;
    private int MemberID;

    public string name
    {
        get { return Name; }
        set { Name = value; }
    }

    public int memberID
    {
        get { return MemberID; }
        set { MemberID = value; }
    }

    public Member(string name, int memberID)
    {
        this.name = name;
        this.memberID = memberID;
    }

    public void BorrowBook(Book book)
    {
        if(book.IsAvailable)
        {
            book.IsAvailable = false;
            Console.WriteLine($"{name} has borrowed the '{book.title}'.");
        }
        else
        {
            Console.WriteLine($"Sorry, {name}. The book is not available.");
        }
    }

}

public class Book
{
    private string Title;
    private int BookID;
    private bool isAvailable;

    public string title
    {
        get { return Title; }
        set { Title = value; }
    }

    public int bookID
    {
        get { return BookID; }
        set { BookID = value; }
    }

    public bool IsAvailable
    {
        get { return isAvailable; }
        set { isAvailable = value; }
    }

    public Book(int bookID,string title)
    {
        this.title = title;
        this.bookID = bookID;
        this.isAvailable = true;
    }

}

public class Library
{
    private List<Member> members;
    private List<Book> books;

    public Library()
    {
        members = new List<Member>();
        books = new List<Book>();
    }

    public void AddMember(Member member)
    {
        members.Add(member);
        Console.WriteLine($"Member { member.name } added to the library.");
    }

    public void AddBook(Book book)
    {
        books.Add(book);
        Console.WriteLine($"Book '{ book.title }' added to the library.");
    }

    public void showbooks()
    {
        foreach (Book book in books)
        {
            Console.WriteLine("Book's Title : " + book.title + " | Availability : " + book.IsAvailable);
        }
    }
}


class Program
    {
    static void Main(string[] args)
    {
        Library library = new Library();
        Member member1 = new Member("Adam", 1);
        Member member2 = new Member("Hana", 2);
        library.AddMember(member1);
        library.AddMember(member2);
        Console.WriteLine( " ");
        Book book1 = new Book(101, "Harry Potter and The Secret Chamber");
        Book book2 = new Book(102, "Little Red Riding Hood");
        library.AddBook(book1);
        library.AddBook(book2);
        Console.WriteLine(" ");
        library.showbooks();
        Console.WriteLine(" ");
        member1.BorrowBook(book1);
        Console.WriteLine(" ");
        member2.BorrowBook(book1); // This will show that the book is not available
        Console.WriteLine(" ");
        member2.BorrowBook(book2); // This will show that the book is available
        Console.WriteLine(" ");
        library.showbooks();
    }
}