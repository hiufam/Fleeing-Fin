// Source: https://refactoring.guru/design-patterns/observer/csharp/example
public interface IObserver
{
  void ObserserUpdate(IObserverableSubject subject);
}

public interface IObserverableSubject
{
  void Attach(IObserver observer);

  void Detach(IObserver observer);

  void Notify();
}
