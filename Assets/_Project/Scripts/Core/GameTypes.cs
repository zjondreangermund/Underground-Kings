namespace UndergroundKings
{
    public enum FighterCombatState
    {
        Neutral,
        Attacking,
        Blocking,
        Dodging,
        Grappling,
        Stunned,
        KnockedDown,
        Recovering
    }

    public enum FighterAction
    {
        LightAttack,
        HeavyAttack,
        Block,
        Dodge,
        Grapple,
        Interact
    }

    public enum MatchPhase
    {
        WaitingForPlayers,
        Countdown,
        Fighting,
        Finished
    }
}
