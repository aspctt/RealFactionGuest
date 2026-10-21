using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace raceQuestPawn;

[StaticConstructorOnStartup]
public static class Core
{
    public static readonly float VanillaRatio;

    static Core()
    {
        new Harmony("raceQuestPawn").PatchAll(Assembly.GetExecutingAssembly());

        var humanlikeModFactionNum = 0;

        foreach (var groupMaker in DefDatabase<FactionDef>.AllDefs.Where(faction =>
                         faction.modContentPack is { PackageId: not null } &&
                         !faction.modContentPack.PackageId.Contains("ludeon") &&
                         !faction.modContentPack.PackageId.Contains("ogliss.alienvspredator") &&
                         !faction.modContentPack.PackageId.Contains("Kompadt.Warhammer.Dryad"))
                     .Select(faction => faction.pawnGroupMakers))
        {
            try
            {
                var isHumanlike = false;
                if (groupMaker == null)
                {
                    continue;
                }

                foreach (var options in groupMaker.Select(pgm => pgm.options))
                {
                    foreach (var props in options.Select(pawnGenOption => pawnGenOption.kind.RaceProps))
                    {
                        if (props == null ||
                            props.intelligence == Intelligence.Humanlike ||
                            props.Humanlike)
                        {
                            isHumanlike = true;
                        }
                    }
                }

                if (!isHumanlike)
                {
                    continue;
                }

                humanlikeModFactionNum++;
            }
            catch
            {
                // ignored
            }
        }

        VanillaRatio = 3f / (humanlikeModFactionNum + 3f);
    }
}