using System;
using System.Collections.Generic;
using System.Linq;
using UniFramework.Log;

namespace UniFramework.Event
{
    public class UniEventGroup
    {
        private readonly Dictionary<Type, List<Action<IEventMessage>>> _cachedActions = new ();
        private readonly Dictionary<Type, List<IEventListener>> _cachedEventListeners = new ();
        
        #region Action-based Listeners
        
        /// <summary>
        /// 添加一个监听
        /// </summary>
        public void AddListener<TEvent>(Action<IEventMessage> listener) where TEvent : IEventMessage
        {
            Type eventType = typeof(TEvent);
            AddListener(eventType, listener);
        }
        
        public void AddListener(Type eventType, Action<IEventMessage> listener)
        {
            if (_cachedActions.ContainsKey(eventType) == false)
                _cachedActions.Add(eventType, new List<Action<IEventMessage>>());

            if (_cachedActions[eventType].Contains(listener) == false)
            {
                _cachedActions[eventType].Add(listener);
                UniEvent.AddListener(eventType, listener);
            }
            else
            {
                UniLogger.Warning($"Event listener is exist : {eventType}");
            }
        }
        
        
        /// <summary>
        /// 移除一个监听
        /// </summary>
        public void RemoveListener<TEvent>(Action<IEventMessage> listener) where TEvent : IEventMessage
        {
            Type eventType = typeof(TEvent);
            RemoveListener(eventType, listener);
        }
        
        public void RemoveListener(Type eventType, Action<IEventMessage> listener)
        {
            if (_cachedActions.ContainsKey(eventType))
            {
                if (_cachedActions[eventType].Contains(listener))
                {
                    _cachedActions[eventType].Remove(listener);
                    UniEvent.RemoveListener(eventType, listener);
                    
                    // 如果该事件类型没有监听器了，移除空的列表
                    if (_cachedActions[eventType].Count == 0)
                    {
                        _cachedActions.Remove(eventType);
                    }
                }
                else
                {
                    UniLogger.Warning($"Event listener is not exist : {eventType}");
                }
            }
            else
            {
                UniLogger.Warning($"Event type is not cached : {eventType}");
            }
        }
        
        #endregion

        #region IEventListener Interface (无条件)

        /// <summary>
        /// 添加无条件事件监听器
        /// </summary>
        public void AddListener<TEvent>(IEventListener<TEvent> listener) where TEvent : IEventMessage
            => AddListener(typeof(TEvent), listener);
        
        /// <summary>
        /// 移除无条件事件监听器
        /// </summary>
        public void RemoveListener<TEvent>(IEventListener<TEvent> listener) where TEvent : IEventMessage
            => RemoveListener(typeof(TEvent), listener);

        #endregion

        #region IEventCndListener Interface (有条件)
        
        /// <summary>
        /// 添加有条件事件监听器
        /// </summary>
        public void AddListener<TEvent>(IEventCndListener<TEvent> listener) where TEvent : IEventMessage
            => AddListener(typeof(TEvent), listener);

        /// <summary>
        /// 移除有条件事件监听器
        /// </summary>
        public void RemoveListener<TEvent>(IEventCndListener<TEvent> listener) where TEvent : IEventMessage
            => RemoveListener(typeof(TEvent), listener);
        
        public void AddListener(Type eventType, IEventListener listener)
        {
            if (_cachedEventListeners.ContainsKey(eventType) == false)
                _cachedEventListeners.Add(eventType, new List<IEventListener>());

            if (!ContainsEventListener(_cachedEventListeners[eventType], listener))
            {
                _cachedEventListeners[eventType].Add(listener);
                UniEvent.AddListener(eventType, listener);
            }
            else
            {
                UniLogger.Warning($"Event listener is exist : {eventType}");
            }
        }

        public void RemoveListener(Type eventType, IEventListener listener)
        {
            if (_cachedEventListeners.ContainsKey(eventType))
            {
                if (RemoveEventListener(_cachedEventListeners[eventType], listener))
                {
                    UniEvent.RemoveListener(eventType, listener);
                    
                    // 如果该事件类型没有监听器了，移除空的列表
                    if (_cachedEventListeners[eventType].Count == 0)
                    {
                        _cachedEventListeners.Remove(eventType);
                    }
                }
                else
                {
                    UniLogger.Warning($"Event listener is not exist : {eventType}");
                }
            }
            else
            {
                UniLogger.Warning($"Event type is not cached : {eventType}");
            }
        }

        /// <summary>
        /// 寻找listener对象上所有实现的IEventListener或者IEventCndListener接口，并绑定这些事件的监听
        /// </summary>
        /// <param name="listener">监听事件的对象</param>
        public void AutoAddListener(IEventListener listener)
        {
            var baseType = typeof(IEventListener<>);
            var cndBaseType = typeof(IEventCndListener<>);
            foreach (var interfaceType in listener.GetType().GetInterfaces()
                         .Where(type => type.IsGenericType))
            {
                var genericType = interfaceType.GetGenericTypeDefinition();
                if(genericType != baseType && genericType != cndBaseType)
                    continue;
                        
                var eventType = interfaceType.GetGenericArguments().First();
                AddListener(eventType, listener);
            }
        }
        
        /// <summary>
        /// 寻找listener对象上所有实现的IEventListener或者IEventCndListener接口，并移除这些事件的监听
        /// </summary>
        /// <param name="listener">监听事件的对象</param>
        public void AutoRemoveListener(IEventListener listener)
        {
            var baseType = typeof(IEventListener<>);
            var cndBaseType = typeof(IEventCndListener<>);
            foreach (var interfaceType in listener.GetType().GetInterfaces()
                         .Where(type => type.IsGenericType))
            {
                var genericType = interfaceType.GetGenericTypeDefinition();
                if(genericType != baseType && genericType != cndBaseType)
                    continue;
                        
                var eventType = interfaceType.GetGenericArguments().First();
                RemoveListener(eventType, listener);
            }
        }
        
        #endregion

        #region Helper Methods
        
        /// <summary>
        /// 检查是否包含指定的事件监听器
        /// </summary>
        private bool ContainsEventListener(List<IEventListener> listeners, IEventListener listener)
        {
            foreach (var item in listeners)
            {
                if (ReferenceEquals(item, listener))
                    return true;
            }
            return false;
        }
        
        /// <summary>
        /// 移除指定的事件监听器
        /// </summary>
        private bool RemoveEventListener(List<IEventListener> listeners, IEventListener listener)
        {
            for (int i = listeners.Count - 1; i >= 0; i--)
            {
                if (ReferenceEquals(listeners[i], listener))
                {
                    listeners.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }
        
        #endregion

        /// <summary>
        /// 移除所有缓存的监听
        /// </summary>
        public void RemoveAllListener()
        {
            // 移除所有 Action-based 监听器
            foreach (var pair in _cachedActions)
            {
                Type eventType = pair.Key;
                for (int i = 0; i < pair.Value.Count; i++)
                {
                    UniEvent.RemoveListener(eventType, pair.Value[i]);
                }
                pair.Value.Clear();
            }
            _cachedActions.Clear();
            
            // 移除所有接口监听器
            foreach (var pair in _cachedEventListeners)
            {
                Type eventType = pair.Key;
                var listeners = pair.Value;
                for (int i = listeners.Count - 1; i >= 0; i--)
                {
                    var listener = listeners[i];
                    UniEvent.RemoveListener(eventType, listener);
                }
                listeners.Clear();
            }
            _cachedEventListeners.Clear();
        }
    }
}