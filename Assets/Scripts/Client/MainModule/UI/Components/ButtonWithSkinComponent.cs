using UApp.Client.UI.Windows.Elements;
using UApp.Core.UI.Components;
using UnityEngine;

public class ButtonWithSkinComponent : HorizonBumpButton
{
    private BaseSkinnableComponent _skinnableComponent;
    public BaseSkinnableComponent Skin
    {
        get
        {
            if(_skinnableComponent == null)
            {
                _skinnableComponent = GetComponent<BaseSkinnableComponent>();
            }

            return _skinnableComponent;
        }
    }
}
