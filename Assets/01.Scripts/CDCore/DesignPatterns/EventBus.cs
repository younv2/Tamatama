/*
 EventBus v0.1

기능 
    - 전역 이벤트 관리
    - 
 Todo
    -
 
 */
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace CD.Core
{
    public static class EventBus
    {
        public static bool LogOnPublish = false;

        public static Dictionary<Type, Delegate> Events = new();

        public static void Subscribe<T>(Action<T> _handler) 
        {
            Type type = typeof(T);

            if (Events.ContainsKey(type))
            {
                Events[type] = Delegate.Combine(Events[type], _handler);
            }
            else
            {
                Events[type] = _handler;
            }
        }
        public static void Publish<T>(T _eventData, [CallerFilePath] string _filePath = "", [CallerMemberName] string _memberName = "") 
        {
            Type type = typeof(T);

            if (Events.TryGetValue(type, out Delegate del))
            {
                (del as Action<T>)?.Invoke(_eventData);
                if (LogOnPublish)
                    CDLogger.Log("이벤트 실행 됨.", CDLogType.System, _filePath, _memberName);
            }
        }

        public static void Unsubscribe<T>(Action<T> _handler)
        {
            Type type = typeof(T);

            if (Events.ContainsKey(type))
            {
                Events[type] = Delegate.Remove(Events[type], _handler);

                if (Events[type] == null)
                    Events.Remove(type);
            }
        }
    }
}
