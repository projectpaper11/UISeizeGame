using TMPro;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Factory.DamageNumber
{
    public class DamageNumberFactory : MonoBehaviour, IFactory<DamageNumbersPro.DamageNumber, DamageNumberSpawnRequest>
    {
        [SerializeField] private DamageNumbersPro.DamageNumber prefab;
        [SerializeField] private TMP_FontAsset textFont;

        private void Awake()
        {
            Factories.Register<DamageNumbersPro.DamageNumber, DamageNumberSpawnRequest>(this);
        }

        private void OnDestroy()
        {
            Factories.Unregister<DamageNumbersPro.DamageNumber, DamageNumberSpawnRequest>();
        }

        public DamageNumbersPro.DamageNumber Create(DamageNumberSpawnRequest request)
        {
            var popup = request.text == null
                ? prefab.Spawn(request.position, request.damage)
                : prefab.Spawn(request.position, request.text);

            if (textFont != null)
            {
                // A pooled popup may previously have displayed a different kind of value.
                var font = request.text == null ? prefab.GetFontMaterial() : textFont;
                if (popup.GetFontMaterial() != font)
                    popup.SetFontMaterial(font);
            }

            return popup;
        }
    }
}
