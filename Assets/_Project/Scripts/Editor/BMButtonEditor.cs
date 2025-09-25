#if UNITY_EDITOR
using RabbitDog.UIExtensions.Editor;
using UnityEditor;

namespace WholeMart.Common.Editor
{
    [CustomEditor(typeof(BMButton))]
    public class BMButtonEditor : RDButtonEditor
    {
    }
}

#endif