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
        /// <param name="stateMachine">The state machine that invoked the state change.</param>
        public virtual void OnStateEnter(BaseStateMachineBehaviour stateMachine) {}

        /// <summary>
        /// A callback invoked when the state is exited on the provided state machine.
        /// </summary>
        /// <param name="stateMachine">The state machine that invoked the state change.</param>
        public virtual void OnStateExit(BaseStateMachineBehaviour stateMachine) {}

        /// <summary>
        /// A callback invoked every frame while the state is active on the
        /// provided state machine.
        /// </summary>
        /// <param name="stateMachine">The state machine that invoked the update.</param>
        /// <param name="deltaTime">The amount of time passed since the last frame.</param>
        public virtual void OnStateUpdate(BaseStateMachineBehaviour stateMachine, float deltaTime) {}
    }

    /// <summary>
    /// A state object for a specified type of state machine.
    /// </summary>
    /// <typeparam name="T">The type of state machine the state object is designed for.</typeparam>
    public class StateMachineState<T> : StateMachineState
        where T : BaseStateMachineBehaviour
    {
        /// <inheritdoc/>
        public override sealed void OnStateEnter(BaseStateMachineBehaviour stateMachine)
        {
            if (stateMachine is T _stateMachine) {
                OnStateEnter(_stateMachine);
            }
        }

        /// <inheritdoc/>
        public override sealed void OnStateExit(BaseStateMachineBehaviour stateMachine)
        {
            if (stateMachine is T _stateMachine) {
                OnStateExit(_stateMachine);
            }
        }

        /// <inheritdoc/>
        public override sealed void OnStateUpdate(BaseStateMachineBehaviour stateMachine, float deltaTime)
        {
            if (stateMachine is T _stateMachine) {
                OnStateUpdate(_stateMachine, deltaTime);
            }
        }

        /// <summary>
        /// A callback invoked when the state is entered on the provided state machine.
        /// </summary>
        /// <param name="stateMachine">The state machine that invoked the state change.</param>
        public virtual void OnStateEnter(T stateMachine) {}

        /// <summary>
        /// A callback invoked when the state is exited on the provided state machine.
        /// </summary>
        /// <param name="stateMachine">The state machine that invoked the state change.</param>
        public virtual void OnStateExit(T stateMachine) {}

        /// <summary>
        /// A callback invoked when the state is entered on the provided state machine.
        /// </summary>
        /// <param name="stateMachine">The state machine that invoked the update.</param>
        /// <param name="deltaTime">The amount of time passed since the last frame.</param>
        public virtual void OnStateUpdate(T stateMachine, float deltaTime) {}
    }

}
