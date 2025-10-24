using System;
using System.Collections.Generic;

public interface ICommand
{
    void Execute();
    void Undo();
}

public class Light
{
    public void On() => Console.WriteLine("Свет включен.");
    public void Off() => Console.WriteLine("Свет выключен.");
}

public class Television
{
    public void On() => Console.WriteLine("Телевизор включен.");
    public void Off() => Console.WriteLine("Телевизор выключен.");
}

public class AirConditioner
{
    public void On() => Console.WriteLine("Кондиционер включен.");
    public void Off() => Console.WriteLine("Кондиционер выключен.");
    public void EnergySaveMode() => Console.WriteLine("Режим экономии энергии активирован.");
}

public class LightOnCommand : ICommand
{
    private Light _light;
    public LightOnCommand(Light light) => _light = light;
    public void Execute() => _light.On();
    public void Undo() => _light.Off();
}

public class LightOffCommand : ICommand
{
    private Light _light;
    public LightOffCommand(Light light) => _light = light;
    public void Execute() => _light.Off();
    public void Undo() => _light.On();
}

public class TelevisionOnCommand : ICommand
{
    private Television _tv;
    public TelevisionOnCommand(Television tv) => _tv = tv;
    public void Execute() => _tv.On();
    public void Undo() => _tv.Off();
}

public class TelevisionOffCommand : ICommand
{
    private Television _tv;
    public TelevisionOffCommand(Television tv) => _tv = tv;
    public void Execute() => _tv.Off();
    public void Undo() => _tv.On();
}

public class AirConditionerOnCommand : ICommand
{
    private AirConditioner _ac;
    public AirConditionerOnCommand(AirConditioner ac) => _ac = ac;
    public void Execute() => _ac.On();
    public void Undo() => _ac.Off();
}

public class AirConditionerOffCommand : ICommand
{
    private AirConditioner _ac;
    public AirConditionerOffCommand(AirConditioner ac) => _ac = ac;
    public void Execute() => _ac.Off();
    public void Undo() => _ac.On();
}

public class MacroCommand : ICommand
{
    private List<ICommand> _commands;
    public MacroCommand(List<ICommand> commands) => _commands = commands;
    public void Execute() { foreach (var c in _commands) c.Execute(); }
    public void Undo() { foreach (var c in _commands) c.Undo(); }
}

public class RemoteControl
{
    private ICommand _onCommand;
    private ICommand _offCommand;
    private List<string> _log = new List<string>();
    public void SetCommands(ICommand onCommand, ICommand offCommand)
    {
        _onCommand = onCommand;
        _offCommand = offCommand;
    }
    public void PressOnButton()
    {
        if (_onCommand == null) { Console.WriteLine("Ошибка: команда не назначена."); return; }
        _onCommand.Execute();
        _log.Add("On");
    }
    public void PressOffButton()
    {
        if (_offCommand == null) { Console.WriteLine("Ошибка: команда не назначена."); return; }
        _offCommand.Execute();
        _log.Add("Off");
    }
    public void PressUndoButton()
    {
        if (_onCommand == null) { Console.WriteLine("Ошибка: команда не назначена."); return; }
        _onCommand.Undo();
        _log.Add("Undo");
    }
    public void ShowLog()
    {
        Console.WriteLine("Журнал команд:");
        foreach (var entry in _log) Console.WriteLine(entry);
    }
}

public abstract class Beverage
{
    public void PrepareRecipe()
    {
        BoilWater();
        Brew();
        PourInCup();
        AddCondiments();
    }
    private void BoilWater() => Console.WriteLine("Кипячение воды...");
    private void PourInCup() => Console.WriteLine("Наливание в чашку...");
    protected abstract void Brew();
    protected abstract void AddCondiments();
}

public class Tea : Beverage
{
    protected override void Brew() => Console.WriteLine("Заваривание чая...");
    protected override void AddCondiments() => Console.WriteLine("Добавление лимона...");
}

public class Coffee : Beverage
{
    protected override void Brew() => Console.WriteLine("Заваривание кофе...");
    protected override void AddCondiments() => Console.WriteLine("Добавление сахара и молока...");
}

public class HotChocolate : Beverage
{
    protected override void Brew() => Console.WriteLine("Смешивание какао с молоком...");
    protected override void AddCondiments() => Console.WriteLine("Добавление маршмеллоу...");
}

public interface IMediator
{
    void SendMessage(string message, Colleague colleague);
}

public abstract class Colleague
{
    protected IMediator _mediator;
    public Colleague(IMediator mediator) => _mediator = mediator;
    public abstract void ReceiveMessage(string message);
}

public class ChatMediator : IMediator
{
    private List<Colleague> _colleagues = new List<Colleague>();
    public void RegisterColleague(Colleague colleague) => _colleagues.Add(colleague);
    public void SendMessage(string message, Colleague sender)
    {
        foreach (var c in _colleagues)
            if (c != sender) c.ReceiveMessage(message);
    }
}

public class User : Colleague
{
    private string _name;
    public User(IMediator mediator, string name) : base(mediator) => _name = name;
    public void Send(string message)
    {
        Console.WriteLine($"{_name} отправляет сообщение: {message}");
        _mediator.SendMessage(message, this);
    }
    public override void ReceiveMessage(string message) => Console.WriteLine($"{_name} получил сообщение: {message}");
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== COMMAND ===");
        var light = new Light();
        var tv = new Television();
        var ac = new AirConditioner();
        var remote = new RemoteControl();
        remote.SetCommands(new LightOnCommand(light), new LightOffCommand(light));
        remote.PressOnButton();
        remote.PressOffButton();
        remote.PressUndoButton();
        remote.SetCommands(new TelevisionOnCommand(tv), new TelevisionOffCommand(tv));
        remote.PressOnButton();
        remote.PressOffButton();
        remote.SetCommands(new AirConditionerOnCommand(ac), new AirConditionerOffCommand(ac));
        remote.PressOnButton();
        ac.EnergySaveMode();
        remote.PressOffButton();
        var macro = new MacroCommand(new List<ICommand> { new LightOnCommand(light), new TelevisionOnCommand(tv), new AirConditionerOnCommand(ac) });
        remote.SetCommands(macro, new MacroCommand(new List<ICommand> { new LightOffCommand(light), new TelevisionOffCommand(tv), new AirConditionerOffCommand(ac) }));
        Console.WriteLine("Макрокоманда:");
        remote.PressOnButton();
        remote.PressOffButton();
        remote.ShowLog();

        Console.WriteLine("\n=== TEMPLATE METHOD ===");
        Beverage tea = new Tea();
        Console.WriteLine("Приготовление чая:");
        tea.PrepareRecipe();
        Console.WriteLine();
        Beverage coffee = new Coffee();
        Console.WriteLine("Приготовление кофе:");
        coffee.PrepareRecipe();
        Console.WriteLine();
        Beverage hotChoco = new HotChocolate();
        Console.WriteLine("Приготовление горячего шоколада:");
        hotChoco.PrepareRecipe();

        Console.WriteLine("\n=== MEDIATOR ===");
        var chat = new ChatMediator();
        var gordon = new User(chat, "Гордон Фримен");
        var alyx = new User(chat, "Аликс Вэнс");
        var barney = new User(chat, "Барни Калхун");
        chat.RegisterColleague(gordon);
        chat.RegisterColleague(alyx);
        chat.RegisterColleague(barney);
        gordon.Send("Всё тихо, но мне кажется, они рядом.");
        alyx.Send("Берегись, Гордон!");
        barney.Send("Покажем им, кто здесь главный!");
    }
}
