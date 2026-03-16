using ConsoleApp9.task;

order order1 = new(1, "alma",4,2.2); ;
Console.WriteLine(order1.Name);
Console.WriteLine(order1.Count);
Console.WriteLine(order1.TotalPrice());
order1.Increase(6);
Console.WriteLine(order1.Count);
order1.ShowInfo();
Onlineorder onlineorder1 = new(2, "armud",2.5, 3, 5.7);
Console.WriteLine(onlineorder1.Count);
Console.WriteLine(onlineorder1.distance);