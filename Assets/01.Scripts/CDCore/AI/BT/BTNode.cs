namespace CD.Core.AI.BT
{
    public enum BTStatus
    {
        Failure,
        Success,
        Running
    }

    public abstract class BTNode
    {
        protected string m_Name;
        public string Name => m_Name;

        public abstract BTStatus Tick();
    }
}
