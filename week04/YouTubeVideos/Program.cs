using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video(
            "Exploring Roatan, Honduras",
            "Travel Adventures",
            620);

        video1.AddComment(new Comment("Maria", "Beautiful place!"));
        video1.AddComment(new Comment("Carlos", "I want to visit someday."));
        video1.AddComment(new Comment("Sara", "Great video!"));
        video1.AddComment(new Comment("Luis", "The beaches look amazing."));

        Video video2 = new Video(
            "Honduran Baleada Recipe",
            "Cooking with Ana",
            480);

        video2.AddComment(new Comment("John", "Looks delicious!"));
        video2.AddComment(new Comment("Emily", "I will try this recipe."));
        video2.AddComment(new Comment("David", "Very easy instructions."));
        video2.AddComment(new Comment("Amanda", "My family loved it."));

        Video video3 = new Video(
            "Top 10 Places in Honduras",
            "World Explorer",
            750);

        video3.AddComment(new Comment("Kevin", "Very informative."));
        video3.AddComment(new Comment("Sofia", "Roatan is my favorite."));
        video3.AddComment(new Comment("Mike", "Excellent recommendations."));
        video3.AddComment(new Comment("Laura", "Thanks for sharing."));

        Video video4 = new Video(
            "Learning Spanish Basics",
            "Language Hub",
            540);

        video4.AddComment(new Comment("Alex", "Helpful lesson."));
        video4.AddComment(new Comment("Emma", "Easy to follow."));
        video4.AddComment(new Comment("Daniel", "Great explanations."));
        video4.AddComment(new Comment("Olivia", "Looking forward to part 2."));

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);
        videos.Add(video4);

        foreach (Video video in videos)
        {
            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"Title: {video.GetTitle()}");
            Console.WriteLine($"Author: {video.GetAuthor()}");
            Console.WriteLine($"Length: {video.GetLength()} seconds");
            Console.WriteLine($"Comments: {video.GetCommentCount()}");
            Console.WriteLine();

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"{comment.GetCommenterName()}: {comment.GetText()}");
            }

            Console.WriteLine();
        }
    }
}