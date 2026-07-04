using System;

namespace CorePolicing.Framework.Behavior
{
    public sealed class AiBehaviorEngine
    {
        public CivilianPersonality GeneratePersonality(string seed)
        {
            int hash = string.IsNullOrEmpty(seed) ? Environment.TickCount : seed.GetHashCode();
            Random random = new Random(hash);

            return new CivilianPersonality(
                NextTrait(random), NextTrait(random), NextTrait(random), NextTrait(random),
                NextTrait(random), NextTrait(random), NextTrait(random), NextTrait(random),
                NextTrait(random), NextTrait(random), NextTrait(random), NextTrait(random));
        }

        public BehaviorDecision Evaluate(BehaviorContext context)
        {
            CivilianPersonality p = context.Personality;
            int fleeScore = p.Impulsiveness + p.Fear + p.CriminalExperience + context.ThreatPressure - p.Patience - p.StressTolerance;
            int complyScore = p.Honesty + p.Patience + p.EmotionalStability + context.OfficerProfessionalism - p.Aggression - context.ThreatPressure;
            int resistScore = p.Aggression + p.Confidence + p.WeaponFamiliarity - p.Fear - context.BackupPresence;

            if (context.ObservedWeapon && resistScore >= 85)
            {
                return new BehaviorDecision(BehaviorAction.Resist, "Subject is confident, aggressive, and weapon-aware.");
            }

            if (fleeScore >= 90)
            {
                return new BehaviorDecision(BehaviorAction.Flee, "Subject stress and criminal experience exceeded compliance pressure.");
            }

            if (complyScore >= 70)
            {
                return new BehaviorDecision(BehaviorAction.Comply, "Subject is likely to comply with clear officer direction.");
            }

            if (p.Honesty < 35 && p.Intelligence > 55)
            {
                return new BehaviorDecision(BehaviorAction.Deceive, "Subject may provide selective or misleading answers.");
            }

            return new BehaviorDecision(BehaviorAction.Negotiate, "Subject is uncertain and may respond to de-escalation.");
        }

        private static int NextTrait(Random random)
        {
            return random.Next(1, 101);
        }
    }

    public sealed class CivilianPersonality
    {
        public int Honesty;
        public int Intelligence;
        public int Confidence;
        public int Aggression;
        public int Patience;
        public int StressTolerance;
        public int EmotionalStability;
        public int CriminalExperience;
        public int WeaponFamiliarity;
        public int Fear;
        public int Awareness;
        public int Impulsiveness;

        public CivilianPersonality(int honesty, int intelligence, int confidence, int aggression, int patience, int stressTolerance, int emotionalStability, int criminalExperience, int weaponFamiliarity, int fear, int awareness, int impulsiveness)
        {
            Honesty = honesty;
            Intelligence = intelligence;
            Confidence = confidence;
            Aggression = aggression;
            Patience = patience;
            StressTolerance = stressTolerance;
            EmotionalStability = emotionalStability;
            CriminalExperience = criminalExperience;
            WeaponFamiliarity = weaponFamiliarity;
            Fear = fear;
            Awareness = awareness;
            Impulsiveness = impulsiveness;
        }
    }

    public sealed class BehaviorContext
    {
        public CivilianPersonality Personality;
        public int ThreatPressure;
        public int OfficerProfessionalism;
        public int BackupPresence;
        public bool ObservedWeapon;

        public BehaviorContext(CivilianPersonality personality)
        {
            Personality = personality;
            OfficerProfessionalism = 50;
        }
    }

    public sealed class BehaviorDecision
    {
        public BehaviorAction Action;
        public string Reason;

        public BehaviorDecision(BehaviorAction action, string reason)
        {
            Action = action;
            Reason = reason;
        }
    }

    public enum BehaviorAction
    {
        Comply,
        Negotiate,
        Deceive,
        Flee,
        Resist
    }
}
