using UnityEngine;
using YG;

namespace Assets.Scripts.Input
{
    public class InputController : MonoBehaviour
    {
        [SerializeField] private InputHandlerPC _pcInput;
        [SerializeField] private InputHandlerMobile _mobileInput;
        [SerializeField] private bool _useMobileInputInEditor = false;
        
        public IInputHandler InputHandler { get; private set; }

        private void Start()
        {
#if UNITY_EDITOR
            if (_useMobileInputInEditor)
            {
                InputHandler = _mobileInput;
            }
            else
            {
                InputHandler = _pcInput;
            }
#else
            if (YG2.envir.isDesktop)
            {
                InputHandler = _pcInput;
            }
            else
            {
                InputHandler = _mobileInput;
            }
#endif
            
            if (InputHandler != null)
                InputHandler.Init();
        }

        private void OnDestroy()
        {
            if (InputHandler != null)
                InputHandler.Dispose();
        }
    }
}