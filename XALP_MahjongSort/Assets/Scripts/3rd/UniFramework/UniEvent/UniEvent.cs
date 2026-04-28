using System;
using System.Collections.Generic;
using UniFramework.Log;
using UnityEngine;
using UniFramework.Reference;

namespace UniFramework.Event
{
    public static class UniEvent
    {
        private class PostWrapper : IReference
        {
            public int PostFrame;
            public int EventID;
            public IEventMessage Message;
            
            public void OnSpawn()
            {
                PostFrame = 0;
                EventID = 0;
                Message = null;
            }
        }

        private static bool _isInitialize = false;
        private static GameObject _driver = null;
        private static readonly Dictionary<int, LinkedList<Action<IEventMessage>>> _eventActions = new (512);
        private static readonly Dictionary<Type, List<IEventListener>> _eventListeners = new (1024);
        private static readonly List<PostWrapper> _postingList = new (64);
        private static readonly Dictionary<(Type, Type), Action<IEventListener, IEventMessage>> _triggerDelegates = new();

        /// <summary>
        /// 初始化事件系统
        /// </summary>
        public static void Initalize()
        {
            if (_isInitialize)
                throw new Exception($"{nameof(UniEvent)} is initialized !");

            if (_isInitialize == false)
            {
                // 创建驱动器
                _isInitialize = true;
                _driver = new UnityEngine.GameObject($"[{nameof(UniEvent)}]");
                _driver.AddComponent<UniEventDriver>();
                UnityEngine.Object.DontDestroyOnLoad(_driver);
                UniLogger.Log($"{nameof(UniEvent)} initalize !");
            }
        }

        /// <summary>
        /// 销毁事件系统
        /// </summary>
        public static void Destroy()
        {
            if (_isInitialize)
            {
                ClearAll();

                _isInitialize = false;
                if (_driver != null)
                    GameObject.Destroy(_driver);
                UniLogger.Log($"{nameof(UniEvent)} destroy all !");
            }
        }

        /// <summary>
        /// 更新事件系统
        /// </summary>
        internal static void Update()
        {
            for (int i = _postingList.Count - 1; i >= 0; i--)
            {
                var wrapper = _postingList[i];
                if (UnityEngine.Time.frameCount > wrapper.PostFrame)
                {
                    SendMessage(wrapper.EventID, wrapper.Message);
                    _postingList.RemoveAt(i);
                    UniReference.Release(wrapper);
                }
            }
        }

        /// <summary>
        /// 清空所有监听
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ClearAll()
        {
            foreach (int eventId in _eventActions.Keys)
            {
                _eventActions[eventId].Clear();
            }
            _eventActions.Clear();
            _eventListeners.Clear();
            _postingList.Clear();
        }

        #region Action-based Listeners
        /// <summary>
        /// 添加监听
        /// </summary>
        public static void AddListener<TEvent>(System.Action<IEventMessage> listener) where TEvent : IEventMessage
        {
            System.Type eventType = typeof(TEvent);
            int eventId = eventType.GetHashCode();
            AddListener(eventId, listener);
        }

        /// <summary>
        /// 添加监听
        /// </summary>
        public static void AddListener(Type eventType, System.Action<IEventMessage> listener)
        {
            int eventId = eventType.GetHashCode();
            AddListener(eventId, listener);
        }

        /// <summary>
        /// 添加监听
        /// </summary>
        public static void AddListener(int eventId, System.Action<IEventMessage> listener)
        {
            if (_eventActions.ContainsKey(eventId) == false)
                _eventActions.Add(eventId, new LinkedList<Action<IEventMessage>>());
            if (_eventActions[eventId].Contains(listener) == false)
                _eventActions[eventId].AddLast(listener);
        }

        /// <summary>
        /// 移除监听
        /// </summary>
        public static void RemoveListener<TEvent>(System.Action<IEventMessage> listener) where TEvent : IEventMessage
        {
            System.Type eventType = typeof(TEvent);
            int eventId = eventType.GetHashCode();
            RemoveListener(eventId, listener);
        }

        /// <summary>
        /// 移除监听
        /// </summary>
        public static void RemoveListener(System.Type eventType, System.Action<IEventMessage> listener)
        {
            int eventId = eventType.GetHashCode();
            RemoveListener(eventId, listener);
        }

        /// <summary>
        /// 移除监听
        /// </summary>
        public static void RemoveListener(int eventId, System.Action<IEventMessage> listener)
        {
            if (_eventActions.ContainsKey(eventId))
            {
                if (_eventActions[eventId].Contains(listener))
                    _eventActions[eventId].Remove(listener);
            }
        }
        #endregion

        #region IEventListener Interface (无条件)
        /// <summary>
        /// 添加无条件事件监听器
        /// </summary>
        public static void AddListener<TEvent>(IEventListener<TEvent> listener) where TEvent : IEventMessage
        {
            Type eventType = typeof(TEvent);
            if (!_eventListeners.ContainsKey(eventType))
            {
                _eventListeners.Add(eventType, new List<IEventListener>());
            }

            var listeners = _eventListeners[eventType];
            foreach (var _listener in listeners)
            {
                if (_listener is IEventListener<TEvent> wrapper && wrapper == listener)
                {
                    UniLogger.Warning($"Event listener is already registered: {eventType}");
                    return;
                }
            }
            listeners.Add(listener);
        }
        
        public static void AddListener(System.Type eventType, IEventListener listener)
        {
            if (!_eventListeners.ContainsKey(eventType))
            {
                _eventListeners.Add(eventType, new List<IEventListener>());
            }

            var listeners = _eventListeners[eventType];
            foreach (var _listener in listeners)
            {
                if (_listener == listener)
                {
                    UniLogger.Warning($"Event listener is already registered: {eventType}");
                    return;
                }
            }
            listeners.Add(listener);
        }

        /// <summary>
        /// 移除无条件事件监听器
        /// </summary>
        public static void RemoveListener<TEvent>(IEventListener<TEvent> listener) where TEvent : IEventMessage
        {
            Type eventType = typeof(TEvent);
            if (!_eventListeners.ContainsKey(eventType))
            {
                return;
            }

            var listeners = _eventListeners[eventType];
            for (int i = 0; i < listeners.Count; i++)
            {
                if (listeners[i] is IEventListener<TEvent> wrapper && wrapper == listener)
                {
                    listeners.RemoveAt(i);
                    return;
                }
            }
        }

        public static void RemoveListener(System.Type eventType, IEventListener listener)
        {
            if (!_eventListeners.ContainsKey(eventType))
            {
                return;
            }
            
            var listeners = _eventListeners[eventType];
            for (int i = 0; i < listeners.Count; i++)
            {
                if (listeners[i] == listener)
                {
                    listeners.RemoveAt(i);
                    return;
                }
            }
        }
        #endregion

        #region IEventCndListener Interface (有条件)
        /// <summary>
        /// 添加有条件事件监听器
        /// </summary>
        public static void AddListener<TEvent>(IEventCndListener<TEvent> listener) where TEvent : IEventMessage
        {
            Type eventType = typeof(TEvent);
            
            if (!_eventListeners.ContainsKey(eventType))
            {
                _eventListeners.Add(eventType, new List<IEventListener>());
            }
            
            var listeners = _eventListeners[eventType];
            foreach (var wrapperObj in listeners)
            {
                if (wrapperObj is IEventCndListener<TEvent> wrapper && wrapper == listener)
                {
                    UniLogger.Warning($"Event condition listener is already registered: {eventType}");
                    return;
                }
            }
            listeners.Add(listener);
        }

        /// <summary>
        /// 移除有条件事件监听器
        /// </summary>
        public static void RemoveListener<TEvent>(IEventCndListener<TEvent> listener) where TEvent : IEventMessage
        {
            Type eventType = typeof(TEvent);
            if (!_eventListeners.ContainsKey(eventType))
            {
                return;
            }
            
            var listeners = _eventListeners[eventType];
            for (int i = 0; i < listeners.Count; i++)
            {
                if (listeners[i] is IEventCndListener<TEvent> wrapper && wrapper == listener)
                {
                    listeners.RemoveAt(i);
                    return;
                }
            }
        }
        #endregion

        /// <summary>
        /// 触发事件监听器
        /// </summary>
        private static void TriggerEventListeners(IEventMessage message)
        {
            Type eventType = message.GetType();

            if (_eventListeners.ContainsKey(eventType))
            {
                var listeners = _eventListeners[eventType];
                for (int i = listeners.Count - 1; i >= 0; i--)
                {
                    var listener = listeners[i];
                    TriggerWithCachedDelegate(listener, message, eventType);
                }
            }
        }
        
        /// <summary>
        /// 使用缓存的委托触发监听器
        /// </summary>
        private static void TriggerWithCachedDelegate(IEventListener listener, IEventMessage message, Type eventType)
        {
            var listenerType = listener.GetType();
            var key = new ValueTuple<Type, Type>(eventType, listenerType);

            if (!_triggerDelegates.TryGetValue(key, out var triggerDelegate))
            {
                triggerDelegate = CreateTriggerDelegate(listenerType, eventType);
                _triggerDelegates[key] = triggerDelegate;
            }
            triggerDelegate?.Invoke(listener, message);
        }

        /// <summary>
        /// 创建触发委托
        /// </summary>
        private static Action<IEventListener, IEventMessage> CreateTriggerDelegate(Type listenerType, Type eventType)
        {
            var interfaces = listenerType.GetInterfaces();
            foreach (var interfaceType in interfaces)
            {
                if (interfaceType.IsGenericType)
                {
                    var genericDefinition = interfaceType.GetGenericTypeDefinition();
                    var genericArgs = interfaceType.GetGenericArguments();
                    if (genericArgs.Length == 1 && genericArgs[0] == eventType)
                    {
                        if (genericDefinition == typeof(IEventListener<>))
                        {
                            var handleMethod = interfaceType.GetMethod("EventHandle");
                            
                            return (listener, message) =>
                            {
                                var typedMessage = Convert.ChangeType(message, eventType);
                                handleMethod.Invoke(listener, new[] { typedMessage });
                            };
                        }
                        
                        if (genericDefinition == typeof(IEventCndListener<>))
                        {
                            var conditionMethod = interfaceType.GetMethod("EventCondition");
                            var handleMethod = interfaceType.GetMethod("EventHandle");
                            
                            return (listener, message) =>
                            {
                                var typedMessage = Convert.ChangeType(message, eventType);
                                var conditionResult = (bool)conditionMethod.Invoke(listener, new[] { typedMessage });
                                if (conditionResult)
                                {
                                    handleMethod.Invoke(listener, new[] { typedMessage });
                                }
                            };
                        }
                    }
                }
            }
            
            return null;
        }

        /// <summary>
        /// 实时广播事件
        /// </summary>
        public static void SendMessage(IEventMessage message)
        {
            int eventId = message.GetType().GetHashCode();
            SendMessage(eventId, message);
        }

        /// <summary>
        /// 实时广播事件
        /// </summary>
        public static void SendMessage(int eventId, IEventMessage message)
        {
            // 触发传统的 Action 监听器
            if (_eventActions.ContainsKey(eventId))
            {
                LinkedList<Action<IEventMessage>> listeners = _eventActions[eventId];
                if (listeners.Count > 0)
                {
                    var currentNode = listeners.Last;
                    while (currentNode != null)
                    {
                        var listener = currentNode.Value;
                        currentNode = currentNode.Previous;
                        listener.Invoke(message);
                    }
                }
            }

            TriggerEventListeners(message);
            
            IReference refClass = message as IReference;
            if (refClass != null)
                UniReference.Release(refClass);
        }

        /// <summary>
        /// 延迟广播事件
        /// </summary>
        public static void PostMessage(IEventMessage message)
        {
            int eventId = message.GetType().GetHashCode();
            PostMessage(eventId, message);
        }

        /// <summary>
        /// 延迟广播事件
        /// </summary>
        public static void PostMessage(int eventId, IEventMessage message)
        {
            var wrapper = UniReference.Spawn<PostWrapper>();
            wrapper.PostFrame = UnityEngine.Time.frameCount;
            wrapper.EventID = eventId;
            wrapper.Message = message;
            _postingList.Add(wrapper);
        }
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void RuntimeInitialize()
        {
            _isInitialize = false;
            _driver = null;
            _eventActions.Clear();
            _eventListeners.Clear();
            _postingList.Clear();
            _triggerDelegates.Clear();
        }
    }
}