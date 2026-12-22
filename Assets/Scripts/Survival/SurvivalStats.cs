using UnityEngine;
using System;

namespace LastWorld.Survival
{
    [Serializable]
    public sealed class SurvivalStats
    {
        [Min(0f)] public float maxHealth = 100f;
        [Min(0f)] public float maxHunger = 100f;
        [Min(0f)] public float maxThirst = 100f;
        [Min(0f)] public float maxStamina = 100f;

        public float health = 100f;
        public float hunger = 100f;
        public float thirst = 100f;
        public float stamina = 100f;

        public void Tick(float deltaTime, float hungerDrainPerSecond, float thirstDrainPerSecond)
        {
            hunger = Mathf.Clamp(hunger - hungerDrainPerSecond * deltaTime, 0f, maxHunger);
            thirst = Mathf.Clamp(thirst - thirstDrainPerSecond * deltaTime, 0f, maxThirst);

            if (hunger <= 0f || thirst <= 0f)
                health = Mathf.Clamp(health - 1.5f * deltaTime, 0f, maxHealth);
        }

        public void RestoreHealth(float amount)
        {
            health = Mathf.Clamp(health + Mathf.Max(0f, amount), 0f, maxHealth);
        }

        public void Eat(float amount)
        {
            hunger = Mathf.Clamp(hunger + Mathf.Max(0f, amount), 0f, maxHunger);
        }

        public void Drink(float amount)
        {
            thirst = Mathf.Clamp(thirst + Mathf.Max(0f, amount), 0f, maxThirst);
        }

        public void RestoreStamina(float amount)
        {
            stamina = Mathf.Clamp(stamina + Mathf.Max(0f, amount), 0f, maxStamina);
        }

        public bool SpendStamina(float amount)
        {
            if (amount < 0f || stamina < amount)
                return false;

            stamina -= amount;
            return true;
        }
    }
}
