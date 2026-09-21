/// <summary>
/// Source: https://refactoring.guru/design-patterns/state/csharp/example
/// </summary>
public class StateContext
{
  public State state = null;
  
  public StateContext(State state = null)
  {
    TransitionTo(state);
  }

  public void TransitionTo(State state)
  {
    if (this.state != null)
      state.OnExist();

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
