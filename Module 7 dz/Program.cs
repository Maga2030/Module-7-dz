using System;
using System.Collections.Generic;
//Command Home
public interface ICommand
{
    void Execute();
    void Undo();
}

public class Light
{
    public void TurnOn() => Console.WriteLine("Light ON");
    public void TurnOff() => Console.WriteLine("Light OFF");
}

public class Door
{
    public void Open() => Console.WriteLine("Door OPEN");
    public void Close() => Console.WriteLine("Door CLOSED");
}

public class Thermostat
{
    int temp = 22;

    public void IncreaseTemperature()
    {
        temp++;
        Console.WriteLine($"Temp: {temp}°C");
    }

    public void DecreaseTemperature()
    {
        temp--;
        Console.WriteLine($"Temp: {temp}°C");
    }
}

public class TurnLightOnCommand : ICommand
{
    Light light;

    public TurnLightOnCommand(Light l) { light = l; }

    public void Execute() => light.TurnOn();
    public void Undo() => light.TurnOff();
}

public class TurnLightOffCommand : ICommand
{
    Light light;

    public TurnLightOffCommand(Light l) { light = l; }

    public void Execute() => light.TurnOff();
    public void Undo() => light.TurnOn();
}

public class OpenDoorCommand : ICommand
{
    Door door;

    public OpenDoorCommand(Door d) { door = d; }

    public void Execute() => door.Open();
    public void Undo() => door.Close();
}

public class CloseDoorCommand : ICommand
{
    Door door;

    public CloseDoorCommand(Door d) { door = d; }

    public void Execute() => door.Close();
    public void Undo() => door.Open();
}

public class IncreaseTemperatureCommand : ICommand
{
    Thermostat t;

    public IncreaseTemperatureCommand(Thermostat tt) { t = tt; }

    public void Execute() => t.IncreaseTemperature();
    public void Undo() => t.DecreaseTemperature();
}

public class SmartHomeController
{
    Stack<ICommand> history = new();

    public void ExecuteCommand(ICommand c)
    {
        c.Execute();
        history.Push(c);
    }

    public void UndoLastCommand()
    {
        if (history.Count > 0)
        {
            var c = history.Pop();
            c.Undo();
        }
        else Console.WriteLine("No commands to undo");
    }
}

public class Program
{
    public static void Main()
    {
        var light = new Light();
        var door = new Door();
        var temp = new Thermostat();
        var home = new SmartHomeController();

        home.ExecuteCommand(new TurnLightOnCommand(light));
        home.ExecuteCommand(new OpenDoorCommand(door));
        home.ExecuteCommand(new IncreaseTemperatureCommand(temp));

        home.UndoLastCommand();
        home.UndoLastCommand();
    }
}
//Template Method Beverage
public abstract class Beverage
{
    public void PrepareBeverage()
    {
        BoilWater();
        Brew();
        PourInCup();
        if (CustomerWantsCondiments()) AddCondiments();
    }

    void BoilWater() => Console.WriteLine("Boiling water");
    void PourInCup() => Console.WriteLine("Pouring into cup");

    protected abstract void Brew();
    protected abstract void AddCondiments();

    protected virtual bool CustomerWantsCondiments()
    {
        Console.Write("Add condiments?: ");
        var input = Console.ReadLine()?.ToLower();
        return input == "yes";
    }
}

public class Tea : Beverage
{
    protected override void Brew() => Console.WriteLine("Steeping the tea");
    protected override void AddCondiments() => Console.WriteLine("Adding lemon");
}

public class Coffee : Beverage
{
    protected override void Brew() => Console.WriteLine("Dripping coffee");
    protected override void AddCondiments() => Console.WriteLine("Adding sugar and milk");
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Making tea:");
        Beverage tea = new Tea();
        tea.PrepareBeverage();

        Console.WriteLine("\nMaking coffee:");
        Beverage coffee = new Coffee();
        coffee.PrepareBeverage();
    }
}
//Mediator Chat
public interface IChatMediator
{
    void RegisterUser(ChatUser user);
    void SendMessage(string message, ChatUser sender);
}

public class ChatRoom : IChatMediator
{
    List<ChatUser> users = new();

    public void RegisterUser(ChatUser user)
    {
        users.Add(user);
        Console.WriteLine($"{user.Name} joined the chat");
    }

    public void SendMessage(string message, ChatUser sender)
    {
        foreach (var user in users)
        {
            if (user != sender)
                user.ReceiveMessage(sender.Name, message);
        }
    }
}

public class ChatUser
{
    IChatMediator mediator;
    public string Name { get; }

    public ChatUser(IChatMediator mediator, string name)
    {
        this.mediator = mediator;
        Name = name;
    }

    public void SendMessage(string message)
    {
        Console.WriteLine($"{Name}: {message}");
        mediator.SendMessage(message, this);
    }

    public void ReceiveMessage(string sender, string message)
    {
        Console.WriteLine($"{Name} received from {sender}: {message}");
    }
}

public class Program
{
    public static void Main()
    {
        var chat = new ChatRoom();

        var Askar = new ChatUser(chat, "Askar");
        var Timur = new ChatUser(chat, "Timur");
        var Rus = new ChatUser(chat, "Rus");

        chat.RegisterUser(Askar);
        chat.RegisterUser(Timur);
        chat.RegisterUser(Rus);

        Askar.SendMessage("Hi everyone!");
        Timur.SendMessage("Hi Askar!");
    }
}