
namespace UniFramework.Machine
{
    public interface IStateNodeInitialize
    {
        void Initialize(params object[] args);
    }
    
    public interface IStateNode
    {
        void OnCreate(StateMachine machine);
        void OnEnter();
        void OnUpdate();
        void OnExit();
    }
}