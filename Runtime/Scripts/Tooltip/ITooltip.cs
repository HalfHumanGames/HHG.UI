using HHG.Common.Runtime;
using UnityEngine;

namespace HHG.UI.Runtime
{
    public interface ITooltip
    {
        public string TooltipText { get; }
        public Vector3 TooltipPosition => this is Component component && component.transform is RectTransform rectTransform ? rectTransform.position : default;
    }
}