
using Cysharp.Threading.Tasks;

namespace CD.Core
{
    public interface IInitializable
    {
        public bool IsInit { get; }

        public UniTask InitAsync();
    }
}
