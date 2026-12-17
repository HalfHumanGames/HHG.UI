using HHG.Common.Runtime;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace HHG.UI.Runtime
{
    [System.Serializable]
    public class InputActionBinding
    {
        [FormerlySerializedAs("action")] public InputActionReference Action;
        [FormerlySerializedAs("bindingId")] public string BindingId;
    }
}