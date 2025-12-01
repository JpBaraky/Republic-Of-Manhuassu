using UnityEngine;
using System.Collections.Generic;

public class DamageOverTimeBehavior : MonoBehaviour
{
    [System.Serializable]
    private struct DOTInstance
    {
        public IDamageable target;
        public float dps;
        public float remaining;
    }

    private readonly List<DOTInstance> activeDots = new List<DOTInstance>();
    private bool running;

    public void ApplyDOT(IDamageable target, float dps, float duration)
    {
        DOTInstance dot = new DOTInstance
        {
            target = target,
            dps = dps,
            remaining = duration
        };

        activeDots.Add(dot);

        if (!running)
            StartCoroutine(DOTRoutine());
    }

    private IEnumerator<WaitForEndOfFrame> DOTRoutine()
    {
        running = true;

        while (activeDots.Count > 0)
        {
            float dt = Time.deltaTime;

            for (int i = activeDots.Count - 1; i >= 0; i--)
            {
                DOTInstance dot = activeDots[i];

                if (dot.target == null)
                {
                    activeDots.RemoveAt(i);
                    continue;
                }

                dot.target.TakeDamage(dot.dps * dt);
                dot.remaining -= dt;

                if (dot.remaining <= 0f)
                {
                    activeDots.RemoveAt(i);
                }
                else
                {
                    activeDots[i] = dot; // reassign modified struct
                }
            }

            yield return new WaitForEndOfFrame();
        }

        running = false;
    }
}
