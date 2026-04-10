using System;

namespace CD.Core.AI.BT
{
    public class BTAction : BTNode
    {
        private Func<BTStatus> m_Action;

        public BTAction(string _name, Func<BTStatus> _action)
        {
            m_Name = _name;
            m_Action = _action;
        }

        public override BTStatus Tick() => m_Action.Invoke();
    }

    public class BTCondition : BTNode
    {
        private Func<bool> m_Condition;

        public BTCondition(string _name, Func<bool> _condition)
        {
            m_Name = _name;
            m_Condition = _condition;
        }

        public override BTStatus Tick() => m_Condition.Invoke() ? BTStatus.Success : BTStatus.Failure;
    }
}
