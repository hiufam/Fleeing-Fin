using System;

public class StateContext
{
  public State state = null;
  public Action<State> OnTransition;
  
  public StateContext(State state = null)
  {
    TransitionTo(state);
  }

  public void TransitionTo(State state)
  {
    this.state?.OnExist();

    if (state != null)
    {
      state.OnEnter();
      this.state = state;
      this.state.SetContext(this);

      OnTransition?.Invoke(state);
    }
  }

  public void FixedUpdateState()
  {
    if (state == null) return;
    state.OnFixedUpdate();
  }
}
