#nullable enable

namespace TCGE
{
    /// <summary>
    /// <see href="https://github.com/shiena/UnityStandaloneFileBrowser/blob/a52ecf62442ab8afa9e19251efd92c3d71f94605/Packages/StandaloneFileBrowser/Samples~/CanvasSample/CanvasSampleOpenFileText.cs"/>
    /// </summary>
    public class CanvasSampleOpenFileText : WebGLButton
    {
        public override void Action() => FileBrowser.OpenFilePanelAsync();
    }
}
