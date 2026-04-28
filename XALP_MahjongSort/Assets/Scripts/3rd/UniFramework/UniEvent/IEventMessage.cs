
namespace UniFramework.Event
{
    public interface IEventMessage
    {
    }

    public interface IEventListener
    {
        
    }

    public interface IEventListener<in TEvent> : IEventListener where TEvent : IEventMessage
    {
        void EventHandle(TEvent message);
    }
    
    public interface IEventCndListener<in TEvent> : IEventListener where TEvent : IEventMessage
    {
        bool EventCondition(TEvent message);
        void EventHandle(TEvent message);
    }
}