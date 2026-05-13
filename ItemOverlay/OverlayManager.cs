using System.Collections.Generic;

namespace OperatorPack.ItemOverlay;

internal sealed class OverlayManager
{
    private readonly List<IOverlayRenderer> _renderers = new();

    public void Register(IOverlayRenderer renderer)
    {
        _renderers.Add(renderer);
    }

    public void RenderAll()
    {
        foreach (var renderer in _renderers)
        {
            if (renderer.ShouldRender())
                renderer.Render();
        }
    }
}
