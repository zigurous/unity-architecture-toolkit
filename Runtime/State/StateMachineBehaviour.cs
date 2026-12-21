using UnityEngine;

namespace Zigurous.Architecture
{
    /// <summary>
    /// A state machine behaviour that can transition between a specified type of states.
    /// </summary>
    /// <typeparam name="T">The type of state the state machine can transition between.</typeparam>
    public class StateMachineBehaviour<T> : BaseStateMachineBehaviour
        where T : StateMachineState
    {
        private T _state = null;

        /// <summary>
        /// The entity's current state.
        /// </summary>
        public T state
        {
            get => _state;
            set => TransitionState(value);
        }

        /// <summary>
        /// Forces the entity to a new state without checking allowed transitions.
        /// </summary>
        /// <param name="state">The state to transition to.</param>
        public virtual void ForceState(T state)
        {
            OnExitState(_state);
            _state = state;
            OnEnterState(_state);
        }

        /// <summary>
        /// Transitions the entity to a new state.
        /// </summary>
        /// <param name="to">The state to transition to.</param>
        /// <returns>True if the state can be transitioned to, false otherwise.</returns>
        public virtual bool TransitionState(T to)
        {
            T from = _state;

            if (CanTransitionState(from, to))
            {
                OnExitState(from);
                _state = to;
                OnTransitionState(from, to);
                OnEnterState(to);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Determines if the entity can transition from a specific state to another.
        /// </summary>
        /// <param name="from">The state transitioning from.</param>
        /// <param name="to">The state transitioning to.</param>
        /// <returns>True if the entity allows the state transition, false otherwise.</returns>
        public virtual bool CanTransitionState(T from, T to)
        {
            if (to != null && to == from) {
                return to.CanTransitionToSelf;
            } else {
                return true;
            }
        }

        /// <summary>
        /// A callback invoked when the entity enters a new state.
        /// </summary>
        /// <param name="state">The new state the entity is entering.</param>
        protected virtual void OnEnterState(T state)
        {
            if (state != null) {
                state.OnEnter(this);
            }
        }

        /// <summary>
        /// A callback invoked when the entity exits a state.
        /// </summary>
        /// <param name="state">The old state the entity is exiting.</param>
        protected virtual void OnExitState(T state)
        {
            if (state != null) {
                state.OnExit(this);
            }
        }

        /// <summary>
        /// A callback invoked when the entity transitions to a new state. This
        /// is called after OnExitState but before OnEnterState. This is not
        /// called if the state is forced changed.
        /// </summary>
        /// <param name="from">The old state the entity is exiting.</param>
        /// <param name="to">The new state the entity is entering.</param>
        protected virtual void OnTransitionState(T from, T to) {}

    }

    /// <summary>
    /// A state machine behaviour that uses general-purpose states.
    /// </summary>
    public class StateMachineBehaviour : StateMachineBehaviour<StateMachineState>
    {
    }

    /// <summary>
    /// The base class all state machine behaviours inherit from.
    /// </summary>
    public abstract class BaseStateMachineBehaviour : MonoBehaviour
    {
    }

}
