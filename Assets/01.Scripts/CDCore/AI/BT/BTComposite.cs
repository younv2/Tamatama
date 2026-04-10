using System.Collections.Generic;

namespace CD.Core.AI.BT
{
    public abstract class BTComposite : BTNode
    {
        protected List<BTNode> m_Children = new();

        public BTComposite AddChild(BTNode _node)
        {
            m_Children.Add(_node);
            return this;
        }
    }

    public class BTSelector : BTComposite
    {
        public BTSelector(string _name) { m_Name = _name; }

        public override BTStatus Tick()
        {
            foreach (var child in m_Children)
            {
                var status = child.Tick();
                if (status != BTStatus.Failure) return status;
            }
            return BTStatus.Failure;
        }
    }

    public class BTSequence : BTComposite
    {
        public BTSequence(string _name) { m_Name = _name; }

        public override BTStatus Tick()
        {
            foreach (var child in m_Children)
            {
                var status = child.Tick();
                if (status != BTStatus.Success) return status;
            }
            return BTStatus.Success;
        }
    }
}
