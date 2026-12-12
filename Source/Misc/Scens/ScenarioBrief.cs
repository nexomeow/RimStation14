using System.Collections.Generic;
using Verse;
using Verse.Sound;
using RimWorld;

namespace RimStation.ScenParts
{
    public class ScenPart_RS_NukeopsBrifieng : ScenPart
    {
        public string briefText = "RS_Scenario_IntroMessage";
        public string soundDefName = "RS_Briefing_NukeOps";

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref briefText, "briefText", "RS_Scenario_IntroMessage");
            Scribe_Values.Look(ref soundDefName, "soundDefName", "RS_Briefing_NukeOps");
        }

        public override void PostGameStart()
        {
            base.PostGameStart();

            LongEventHandler.ExecuteWhenFinished(() =>
            {
                Messages.Message(briefText.Translate(), MessageTypeDefOf.NeutralEvent, historical: true);

                var targetSound = (string.IsNullOrEmpty(soundDefName) || soundDefName == "IntroSoundDef") 
                    ? "RS_Briefing_NukeOps" 
                    : soundDefName;

                SoundDef introSound = DefDatabase<SoundDef>.GetNamedSilentFail(targetSound);
                if (introSound != null)
                {
                    introSound.PlayOneShotOnCamera();
                }
            });
        }
    }
}