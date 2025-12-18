using Task2;


Task2.Post post1 = new Task2.Post()
{
    Title = "Life",
    Description = "Life is beautiful.",
    LikeCount = 32, 
    Comments = {"Good", "Amazing", "The best post I've ever read", "It was interesting"}
};
post1.Publish();
post1.Like();

Post post2 = new Post()
{
    Title = "Movies",
    Description = "Best movies in 2021",
    LikeCount = 32, 
    Comments = {"Good", "Amazing", "The best post I've ever read", "It was interesting"}
};
post2.Publish();
post2.Like();

Post post3 = new Post()
{
    Title = "Manager",
    Description = "How to become a good manager",
    LikeCount = 3, 
    Comments = {"Good", "Amazing", "The best post I've ever read", "It was interesting"}
};
post3.Publish();
post3.Like();

Post post4 = new Post()
{
    Title = "Books",
    Description = "The list of best books in 20th century",
    LikeCount = 323, 
    Comments = {"Good", "Amazing", "The best post I've ever read", "It was interesting"}
};
post4.Publish();
post4.Like();

Post post5 = new Post()
{
    Title = "History",
    Description = "View to the past",
    LikeCount = 45, 
    Comments = {"Good", "Amazing", "The best post I've ever read", "It was interesting"}
};
post5.Publish();
post5.Like();

post1.GetPost();
System.Console.WriteLine();
post2.GetPost();
System.Console.WriteLine();
post3.GetPost();
System.Console.WriteLine();
post4.GetPost();
System.Console.WriteLine();
post5.GetPost();
System.Console.WriteLine();











