/// <summary>
/// Source: https://refactoring.guru/design-patterns/state/csharp/example
/// </summary>
public class StateContext
{
  private State state = null;
  
  public StateContext(State state = null)
  {
    TransitionTo(state);
  }

  public void TransitionTo(State state)
  {
    if (state != null)
    {
      state.OnEnter();
      this.state = state;
      this.state.SetContext(this);
    }
  }

  public void FixedUpdateState()
  {
    if (state == null) return;
    state.OnFixedUpdate();
  }
}
