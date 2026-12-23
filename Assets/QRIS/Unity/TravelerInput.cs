using UnityEngine;
using UnityEngine.InputSystem;

namespace Qris
{
    // One map for both journey and album. Edges are retained even when a
    // complete press/release happens between two presentation frames.
    public sealed class TravelerInput : System.IDisposable
    {
        readonly InputActionMap map = new InputActionMap("Journey");
        public InputActionMap Actions=>map;
        readonly InputAction[] actions = new InputAction[18];
        Key pending;
        bool fromPad;
        Vector2 lastPixel;
        public TravelerInput()
        {
            Bind(Key.Left,"a","leftArrow","dpad/left","leftStick/left");
            Bind(Key.Right,"d","rightArrow","dpad/right","leftStick/right");
            Bind(Key.Up,"w","upArrow","dpad/up","leftStick/up");
            Bind(Key.Down,"s","downArrow","dpad/down","leftStick/down");
            Bind(Key.Jump,"space","z","buttonSouth");
            Bind(Key.Sing,"e","x","buttonWest");
            Bind(Key.Umbrella,"leftShift","rightShift","buttonEast","rightTrigger","<Keyboard>/c");
            Bind(Key.Accept,"enter","numpadEnter");
            Bind(Key.Back,"escape",null);
            Bind(Key.Pause,"p",null,"start");
            Bind(Key.Book,"tab","j","buttonNorth");
            Bind(Key.Mute,"m",null);
            Bind(Key.Full,"f","f11");
            Bind(Key.Reset,"r",null,"select");
            Bind(Key.Previous,"leftBracket",null,"leftShoulder");
            Bind(Key.Next,"rightBracket",null,"rightShoulder");
            Bind(Key.Click,null,null,"<Mouse>/leftButton");
            Bind(Key.Photo,"q",null,"rightStickPress");
            map.Enable();
        }
        void Bind(Key button,string first,string other,params string[] controller)
        {
            int index=0;while((Key)(1<<index)!=button)index++;
            var input=actions[index]=map.AddAction(button.ToString(),InputActionType.Button);
            if(first!=null)input.AddBinding("<Keyboard>/"+first);
            if(other!=null)input.AddBinding("<Keyboard>/"+other);
            foreach(string path in controller)
                input.AddBinding(path.StartsWith("<")?path:"<Gamepad>/"+path);
            input.performed+=ctx=>{
                pending|=button;
                fromPad=ctx.control.device is Gamepad;
            };
        }
        public Controls Read()
        {
            var ctl=new Controls {tap=pending,pad=fromPad,mouse=(-1000,-1000)};
            pending=Key.None;
            if(Keyboard.current!=null&&(Keyboard.current.leftMetaKey.isPressed||Keyboard.current.rightMetaKey.isPressed))
                ctl.tap&=~Key.Photo;
            for(int i=0;i<actions.Length;i++)
                if(actions[i]!=null&&actions[i].IsPressed())ctl.held|=(Key)(1<<i);
            if(Mouse.current!=null) {
                var pos=Mouse.current.position.ReadValue();
                float scale=Mathf.Max(.001f,Mathf.Min(Screen.width/1600f,Screen.height/900f));
                ctl.mouse=new V(800+(pos.x-Screen.width*.5f)/scale,450-(pos.y-Screen.height*.5f)/scale);
                ctl.pointer=(pos-lastPixel).sqrMagnitude>.24f;
                if(ctl.pointer) {
                    lastPixel=pos;fromPad=ctl.pad=false;
                }
            }
            return ctl;
        }
        public void Clear(){pending=Key.None;}
        public void Dispose(){map.Disable();map.Dispose();}
    }
}
