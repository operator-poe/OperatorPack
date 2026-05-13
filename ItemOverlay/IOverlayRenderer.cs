namespace OperatorPack.ItemOverlay;

internal interface IOverlayRenderer
{
    bool ShouldRender();
    void Render();
}
