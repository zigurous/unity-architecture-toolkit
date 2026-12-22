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
            set => SetState(value);
        }

        /// <summary>
        /// Forces the entity to a new state without checking allowed transitions.
        /// </summary>
        /// <param name="state">The state to transition to.</param>
        public virtual void ForceState(T state)
        {
            OnStateExit(_state);
            _state = state;
            OnStateEnter(_state);
        }

        /// <summary>
        /// Transitions the entity to a new state if the state change is allowed.
        /// </summary>
        /// <param name="to">The state to transition to.</param>
        /// <returns>True if the state change is allowed, false otherwise.</returns>
        public virtual bool SetState(T to)
        {
            T from = _state;

            if (CanTransitionState(to, from))
            {
                OnStateExit(from);
                _state = to;
                OnStateTransition(to, from);
                OnStateEnter(to);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Animates the entity to a new state if the state change is allowed.
        /// </summary>
        /// <param name="to">The state to transition to.</param>
        /// <returns>The animation coroutine if the state change is allowed, null otherwise.</returns>
        public virtual Coroutine AnimateState(T to)
        {
            T from = _state;

            if (SetState(to)) {
                return AnimateState(to, from);
            } else {
                return null;
            }
        }

        /// <summary>
        /// Returns the animation coroutine for a change from one state to another.
        /// </summary>
        /// <param name="to">The state animating to.</param>
        /// <param name="from">The state animating from.</param>
        /// <returns>The animation coroutine of the state change.</returns>
        protected virtual Coroutine AnimateState(T to, T from)
        {
            return null;
        }

        /// <summary>
        /// Determines if the entity can transition from a specific state to another.
        /// </summary>
        /// <param name="to">The state transitioning to.</param>
        /// <param name="from">The state transitioning from.</param>
        /// <returns>True if the entity allows the state transition, false otherwise.</returns>
        public virtual bool CanTransitionState(T to, T from)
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
        protected virtual void OnStateEnter(T state)
        {
            if (state != null) {
                state.OnStateEnter(this);
            }
        }

        /// <summary>
        /// A callback invoked when the entity exits a state.
        /// </summary>
        /// <param name="state">The old state the entity is exiting.</param>
        protected virtual void OnStateExit(T state)
        {
            if (state != null) {
                state.OnStateExit(this);
            }
        }

        /// <summary>
        /// A callback invoked when the entity transitions to a new state. This
        /// is called after OnExitState but before OnEnterState. This is not
        /// called if the state is forced changed.
        /// </summary>
        /// <param name="to">The new state the entity is entering.</param>
        /// <param name="from">The old state the entity is exiting.</param>
        protected virtual void OnStateTransition(T to, T from) {}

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
