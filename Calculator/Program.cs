
using System;
using System.Collections.Generic;

// Observer Interface
interface IObserver
{
    void Update(string video);
}

// Subject
class YouTubeChannel
{
    private List<IObserver> subscribers = new List<IObserver>();

    // Subscribe Method
    public void Subscribe(IObserver observer)
    {
        subscribers.Add(observer);
    }

    // Upload Video Method
    public void UploadVideo(string video)
    {
        Console.WriteLine("\nNew Video: " + video);

        foreach (var subscriber in subscribers)
        {
            subscriber.Update(video);
        }
    }
}

// Concrete Observer
class Subscriber : IObserver
{
    private string name;

    // Constructor
    public Subscriber(string name)
    {
        this.name = name;
    }

    // Update Method
    public void Update(string video)
    {
        Console.WriteLine(
            name + " received notification: " + video
        );
    }
}

// Main Program
class Program
{
    static void Main()
    {
        // Create YouTube Channel
        YouTubeChannel channel = new YouTubeChannel();

        // Create Subscribers
        IObserver user1 = new Subscriber("Umar");
        IObserver user2 = new Subscriber("Ali");
        IObserver user3 = new Subscriber("Ahmed");

        // Subscribe Users
        channel.Subscribe(user1);
        channel.Subscribe(user2);
        channel.Subscribe(user3);

        // Upload Video
        channel.UploadVideo("Observer Pattern in C#");
    }
}
