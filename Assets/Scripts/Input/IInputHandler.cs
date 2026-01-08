using UnityEngine;

namespace Assets.Scripts.Input
{
    public interface IInputHandler
    {
        Vector2 MoveInput { get; }
        bool JumpInput { get; }
        Vector2 LookInput { get; }
        float ZoomInput { get; }

        void Init();
        void Dispose();
    }
}