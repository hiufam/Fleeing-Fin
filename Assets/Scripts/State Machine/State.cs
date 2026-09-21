/// <summary>
/// Source: https://refactoring.guru/design-patterns/state/csharp/example
/// </summary>
public abstract class State
{
  protected StateContext stateContext;
  
  public void SetContext(StateContext stateContext)
  {
    this.stateContext = stateContext;
  }

  public abstract void OnEnter();
  public abstract void OnExist();

  public virtual void OnFixedUpdate() {}
}
