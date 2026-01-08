using UnityEngine;

namespace Assets.Scripts.Input
{
    public class InputHandlerPC: MonoBehaviour, IInputHandler
    {
        public Vector2 MoveInput => new Vector2(UnityEngine.Input.GetAxis("Horizontal"), UnityEngine.Input.GetAxis("Vertical"));
        public bool JumpInput => UnityEngine.Input.GetButtonDown("Jump");

        public Vector2 LookInput
        {
            get
            {
                if (UnityEngine.Input.GetKey(KeyCode.Mouse1))
                {
                    return new Vector2(UnityEngine.Input.GetAxis("Mouse X"), UnityEngine.Input.GetAxis("Mouse Y")).normalized;
                }
                else
                {
                    return Vector2.zero;
                }
            }
        }
        public float ZoomInput => UnityEngine.Input.GetAxis("Mouse ScrollWheel");

        public void Init()
        {
            
        }

        public void Dispose()
        {
            
        }
    }
}