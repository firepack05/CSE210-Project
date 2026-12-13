
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Video video1 = new Video("C# Tutorial", "Code Academy", 600);
        Video video2 = new Video("Gaming Highlights", "Kyle", 420);
        Video video3 = new Video("Robotics Build", "Robot Builder", 900);

        video1.AddComment(new Comment("Kyle", "Great tutorial!"));
        video1.AddComment(new Comment("Alex", "Very helpful."));
        video1.AddComment(new Comment("Sam", "Thanks for sharing!"));

        video2.AddComment(new Comment("John", "Awesome gameplay."));
        video2.AddComment(new Comment("Kyle", "That was fun."));
        video2.AddComment(new Comment("Mia", "Nice video!"));

        video3.AddComment(new Comment("Alex", "Cool robot."));
        video3.AddComment(new Comment("Sam", "Great design."));
        video3.AddComment(new Comment("John", "I want to build one."));

        List<Video> videos = new List<Video>
        {
            video1, video2, video3
        };

        foreach (Video video in videos)
        {
            video.Display();
        }
    }
}
