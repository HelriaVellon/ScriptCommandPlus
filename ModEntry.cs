using StardewModdingAPI;
using StardewValley;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ScriptCommandPlus
{
    public class ModEntry : Mod
    {
        public static IMonitor ModMonitor;
        public static object PolyamoryApi;

        public override void Entry(IModHelper helper)
        {
            ModMonitor = this.Monitor;
            helper.Events.GameLoop.GameLaunched += OnGameLaunched;

            StardewValley.Event.RegisterCommand("propose", CustomCommands.ProposeCommand);
            StardewValley.Event.RegisterCommand("breakup", CustomCommands.BreakupCommand);
            StardewValley.Event.RegisterCommand("divorce", CustomCommands.DivorceCommand);

            helper.ConsoleCommands.Add("propose", "Usage: propose <NPC name>", (command, args) =>
            {
                string[] combinedArgs = new[] { command }.Concat(args).ToArray();
                CustomCommands.ProposeCommand(null, combinedArgs, null);
            });
            helper.ConsoleCommands.Add("divorce", "Usage: divorce <NPC name>", (command, args) =>
            {
                string[] combinedArgs = new[] { command }.Concat(args).ToArray();
                CustomCommands.DivorceCommand(null, combinedArgs, null);
            });
            helper.ConsoleCommands.Add("breakup", "Usage: breakup <NPC name>", (command, args) =>
            {
                string[] combinedArgs = new[] { command }.Concat(args).ToArray();
                CustomCommands.BreakupCommand(null, combinedArgs, null);
            });
        }

        private void OnGameLaunched(object sender, StardewModdingAPI.Events.GameLaunchedEventArgs e)
        {
            PolyamoryApi = Helper.ModRegistry.GetApi("ApryllForever.PolyamorySweetLove");
            if (PolyamoryApi is null)
            {
                ModMonitor.Log("PolyamorySweetLove API not found. Compatibility features will be disabled.", LogLevel.Warn);
            }
            else
            {
                ModMonitor.Log("Successfully hooked into PolyamorySweetLove API.", LogLevel.Info);
                CustomCommands.Initialize(ModMonitor, PolyamoryApi);
            }
        }
    }
}