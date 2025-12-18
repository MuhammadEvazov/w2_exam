using System;

namespace Task2;

public class Post
{
    public string Title { get; set; }

    public string Description { get; set; }

    public int LikeCount { get; set; }

    public List<string> Comments { get; set; }

    private bool _siPublished;

    public void Publish()
    {
        System.Console.WriteLine("The post is published.");
        _siPublished = true;
    }

    public void Like()
    {
        LikeCount++;
    }

    public void Comment(string message)
    {
        Comments.Add(message);
    }

    public void GetPost()
    {
        System.Console.WriteLine($"Title: {Title}\nDescription: {Description}\nLikeCount: {LikeCount}\nComments: ");
    }

    
}
