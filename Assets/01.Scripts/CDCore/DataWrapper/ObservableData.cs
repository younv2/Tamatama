
namespace CD.Core
{
    public delegate void OnDataSetNotify<T>(T _prev, T _data);
    public class ObservableData<T>
    {
        private event OnDataSetNotify<T> m_OnDataSetNotifyEvent;

        private T m_Value;
        public T Value
        {
            get
            {
                return m_Value;
            }
            set
            {
                var prev = m_Value;
                m_Value = value;
                m_OnDataSetNotifyEvent?.Invoke(prev, m_Value);
            }
        }

        public ObservableData()
        {
            m_OnDataSetNotifyEvent = null;
        }

        public void SetData(T _value, bool _doNotify)
        {
            var prev = m_Value;
            m_Value = _value;
            if (_doNotify)
                m_OnDataSetNotifyEvent?.Invoke(prev, Value);
        }

        public void ForceNotify()
        {
            m_OnDataSetNotifyEvent?.Invoke(Value, Value);
        }

        public void Subscribe(OnDataSetNotify<T> _onNotify)
        {
            m_OnDataSetNotifyEvent += _onNotify;
        }
        public void Unsubscribe(OnDataSetNotify<T> _onNotify)
        {
            m_OnDataSetNotifyEvent -= _onNotify;
        }
    }


}

