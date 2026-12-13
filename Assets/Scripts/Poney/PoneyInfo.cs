using Ink.UnityIntegration;
using Sketch.VN;
using UnityEngine;

namespace KatsisVJam.Poney
{
    [CreateAssetMenu(menuName = "ScriptableObject/PoneyInfo", fileName = "PoneyInfo")]
    public class PoneyInfo : VNCharacterInfo
    {
        public InkFile Story;
    }
}
