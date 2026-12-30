#nullable enable

namespace TCGE
{
    public class FullScreen : WebGLButton
    {
        public override void Action() => WebGLSupport.WebGLWindow.SwitchFullscreen();
    }
}
