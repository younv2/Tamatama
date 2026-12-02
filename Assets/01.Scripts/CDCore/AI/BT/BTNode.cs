namespace CD.Core.AI.BT
{
    public abstract class BTNode
    {
        protected string m_Name;
        public string Name => m_Name;

        public abstract BTStatus Tick();
    }
}
