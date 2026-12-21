using UnityEngine;

namespace Zigurous.Architecture
{
    /// <summary>
    /// A state object for a state machine.
    /// </summary>
    [CreateAssetMenu(fileName = "State", menuName = "Zigurous/State Machine/State")]
    [HelpURL("https://docs.zigurous.com/com.zigurous.architecture/api/Zigurous.Architecture/StateMachineState")]
    public class StateMachineState : ScriptableObjectWithGUID
    {
        /// <summary>
        /// Whether the state can transition to itself (default=false).
        /// </summary>
        public virtual bool CanTransitionToSelf => false;

        /// <summary>
        /// A callback invoked when the state is entered on the provided state machine.
        /// </summary>
        /// <param name="stateMachine">The state machine that the state was changed on.</param>
        public virtual void OnEnter(BaseStateMachineBehaviour stateMachine) {}

        /// <summary>
        /// A callback invoked when the state is exited on the provided state machine.
        /// </summary>
        /// <param name="stateMachine">The state machine that the state was changed on.</param>
        public virtual void OnExit(BaseStateMachineBehaviour stateMachine) {}
    }

    /// <summary>
    /// A state object for a specified type of state machine.
    /// </summary>
    /// <typeparam name="T">The type of state machine the state object is designed for.</typeparam>
    public class StateMachineState<T> : StateMachineState
        where T : BaseStateMachineBehaviour
    {
        /// <inheritdoc/>
        public override sealed void OnEnter(BaseStateMachineBehaviour stateMachine)
        {
            if (stateMachine is T _stateMachine) {
                OnEnter(_stateMachine);
            }
        }

        /// <inheritdoc/>
        public override sealed void OnExit(BaseStateMachineBehaviour stateMachine)
        {
            if (stateMachine is T _stateMachine) {
                OnExit(_stateMachine);
            }
        }

        /// <summary>
        /// A callback invoked when the state is entered on the provided state machine.
        /// </summary>
        /// <param name="stateMachine">The state machine that the state was changed on.</param>
        public virtual void OnEnter(T stateMachine) {}

        /// <summary>
        /// A callback invoked when the state is exited on the provided state machine.
        /// </summary>
        /// <param name="stateMachine">The state machine that the state was changed on.</param>
        public virtual void OnExit(T stateMachine) {}
    }

}
