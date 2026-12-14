using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HumanTouch
{
    /// <summary>
    /// Raycasts from the camera, shows the interaction prompt, subtly highlights the target
    /// and calls Interact() on E.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        public float range = 2.6f;

        private IInteractable current;
        private Component currentComponent;
        private readonly List<Renderer> highlighted = new List<Renderer>();
        private MaterialPropertyBlock mpb;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        public static IInteractable Current { get; private set; }

        private void Awake() => mpb = new MaterialPropertyBlock();

        private void Update()
        {
            IInteractable found = null;
            Component foundComp = null;

            if (InputGate.InteractAllowed)
            {
                var ray = new Ray(transform.position, transform.forward);
                if (Physics.Raycast(ray, out var hit, range, ~(1 << 2), QueryTriggerInteraction.Collide))
                {
                    var i = hit.collider.GetComponentInParent<IInteractable>();
                    if (i != null && i.CanInteract)
                    {
                        found = i;
                        foundComp = i as Component;
                    }
                }
            }

            if (foundComp != currentComponent)
            {
                ClearHighlight();
                current = found;
                currentComponent = foundComp;
                if (foundComp is Interactable it && it.highlight) ApplyHighlight(foundComp.gameObject);
            }
            Current = current;

            HUD.Instance?.SetPrompt(current != null ? current.Prompt : null);

            var kb = Keyboard.current;
            if (current != null && kb != null && kb.eKey.wasPressedThisFrame && InputGate.InteractAllowed)
            {
                var target = current;
                ClearHighlight();
                current = null;
                currentComponent = null;
                target.Interact();
            }
        }

        private void ApplyHighlight(GameObject go)
        {
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                if (r is ParticleSystemRenderer || r.sharedMaterial == null) continue;
                if (!r.sharedMaterial.HasProperty(BaseColorId)) continue;
                Color c = r.sharedMaterial.GetColor(BaseColorId);
                r.GetPropertyBlock(mpb);
                mpb.SetColor(BaseColorId, new Color(Mathf.Min(1, c.r * 1.18f + 0.04f), Mathf.Min(1, c.g * 1.18f + 0.05f), Mathf.Min(1, c.b * 1.18f + 0.07f), c.a));
                r.SetPropertyBlock(mpb);
                highlighted.Add(r);
            }
        }

        private void ClearHighlight()
        {
            foreach (var r in highlighted)
            {
                if (r == null) continue;
                r.GetPropertyBlock(mpb);
                mpb.Clear();
                r.SetPropertyBlock(mpb);
            }
            highlighted.Clear();
        }

        private void OnDisable()
        {
            ClearHighlight();
            Current = null;
            HUD.Instance?.SetPrompt(null);
        }
    }
}
