using System;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace VFEEmpire
{
	public class JobGiver_ParadeLead : ThinkNode_JobGiver
	{


		protected override Job TryGiveJob(Pawn pawn)
		{
			var parade = pawn.GetLord()?.LordJob as LordJob_Parade;			
			var destination = parade.Destination;
			//The whole outdoors is one room, so at a stop outdoors a stellarch whom a draft or the way back onto the map left far
			//from it still has to walk up to it
			if(parade.AtDestination && (GatheringsUtility.InGatheringArea(pawn.Position, destination, pawn.Map)
				|| !pawn.CanReach(destination, PathEndMode.OnCell, Danger.Deadly)))
            {
				return null;
            }
			var job = JobMaker.MakeJob(InternalDefOf.VFEE_ParadeWalk, destination);
			job.locomotionUrgency = LocomotionUrgency.Amble;
			return job;
		}


	}
}
