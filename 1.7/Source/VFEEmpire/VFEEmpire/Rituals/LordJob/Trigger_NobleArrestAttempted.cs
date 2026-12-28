using RimWorld;
using Verse.AI.Group;

namespace VFEEmpire;

//Never fires. An arrest attempt tells the group, and then fails the quest, before the noble accepts or refuses. Either one
//sends the nobles to their shuttle, and a noble already beside it was aboard before the colonist could take them. So the
//noble leaves the group first: one who accepts is taken, and one who refuses walks off the map
public class Trigger_NobleArrestAttempted : Trigger
{
    public override bool ActivateOn(Lord lord, TriggerSignal signal)
    {
        if (signal.type == TriggerSignalType.PawnArrestAttempted && signal.Pawn is { } noble && noble.Faction == lord.faction
            && lord.LordJob is LordJob_Parade parade && lord.ownedPawns.Contains(noble))
        {
            lord.RemovePawn(noble);
            GuestShuttleUtility.ForgetGuest(parade.shuttle, noble);
        }
        return false;
    }
}
