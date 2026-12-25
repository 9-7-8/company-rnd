namespace CompanyRnD
{
    /// <summary>The research tracks a project can be on. These words are saved in the R&amp;D save, sent between
    /// players and taken by the public Api, so their text must never change.</summary>
    internal static class TrackId
    {
        /// <summary>The first research of a piece of gear: it can be made and bought afterwards.</summary>
        public const string Unlock = "unlock";
        /// <summary>Stronger: more damage, a bigger effect.</summary>
        public const string Effect = "effect";
        /// <summary>Lasts longer, or more uses.</summary>
        public const string Duration = "duration";
        /// <summary>A lower price in the store (the name is from when it gave more items per purchase).</summary>
        public const string Yield = "yield";
        /// <summary>Ready again sooner, or more shots per charge.</summary>
        public const string Cooldown = "cooldown";
        /// <summary>The broken robot only: turns it into a new research robot.</summary>
        public const string Repair = "repair";
    }
}
