using StardewModdingAPI;
using StardewValley;
using StardewValley.Network;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace ScriptCommandPlus
{
    public static class CustomCommands
    {
        private static IMonitor Monitor;
        private static object PolyamoryApi;

        public static void Initialize(IMonitor monitor, object api)
        {
            Monitor = monitor;
            PolyamoryApi = api;
        }

      
        private static bool IsPlayerTrulyEngaged()
        {
        
            foreach (var friendship in Game1.player.friendshipData.Pairs)
            {
                if (friendship.Value.Status == FriendshipStatus.Engaged)
                {
                    Monitor.Log($"Engagement detected with NPC: {friendship.Key}", LogLevel.Info);
                    return true;
                }
            }
         
            if (Game1.player.team.friendshipData.Length > 0)
            {
                if (Game1.player.team.friendshipData.Pairs is IEnumerable<KeyValuePair<FarmerPair, Friendship>> pairs)
                {
                    foreach (var friendshipEntry in pairs)
                    {
                        if (friendshipEntry.Value.Status == FriendshipStatus.Engaged)
                        {
                            Monitor.Log("Engagement detected with another player.", LogLevel.Info);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public static void ProposeCommand(Event evt, string[] args, EventContext ctx)
        {
        
            if (IsPlayerTrulyEngaged())
            {
                Game1.showRedMessage("You are already engaged to someone, you can't accept another proposal!");
                if (evt != null) evt.CurrentCommand++;
                return;
            }

            if (args.Length < 2)
            {
                Game1.showRedMessage("Usage: /propose <NPC name>");
                if (evt != null) evt.CurrentCommand++;
                return;
            }

            string npcName = args[1];
            NPC npc = Game1.getCharacterFromName(npcName);
            if (npc == null || !npc.isVillager() || !npc.datable.Value)
            {
                Game1.showRedMessage($"Could not find a datable villager named {npcName}.");
                if (evt != null) evt.CurrentCommand++;
                return;
            }

            if (Game1.player.getFriendshipHeartLevelForNPC(npcName) < 10)
            {
                Game1.showRedMessage($"You need 10 hearts with {npcName} to propose.");
                if (evt != null) evt.CurrentCommand++;
                return;
            }

            Monitor.Log($"Forcefully proposing to {npcName}. Bypassing vanilla isEngaged() check.", LogLevel.Info);

            if (!Game1.player.friendshipData.TryGetValue(npcName, out Friendship friendship))
            {
                friendship = new Friendship();
                Game1.player.friendshipData.Add(npcName, friendship);
            }

            friendship.Status = FriendshipStatus.Engaged;

            WorldDate weddingDate = new WorldDate(Game1.Date);
            weddingDate.TotalDays += 3;
            while (!Game1.canHaveWeddingOnDay(weddingDate.DayOfMonth, weddingDate.Season))
            {
                weddingDate.TotalDays++;
            }
            friendship.WeddingDate = weddingDate;

            Game1.player.mailForTomorrow.Add("weddingInvite");

            Game1.showGlobalMessage($"You are now engaged to {npcName}! The wedding is in 3 days.");

            if (evt != null)
            {
                evt.CurrentCommand++;
            }
        }


       
        public static void DivorceCommand(Event evt, string[] args, EventContext ctx)
        {
            if (PolyamoryApi is null)
            {
                Game1.showRedMessage("PolyamorySweetLove mod not active.");
                if (evt != null) evt.CurrentCommand++;
                return;
            }
            if (args.Length < 2)
            {
                Game1.showRedMessage("Usage: /divorce <NPC name>");
                if (evt != null) evt.CurrentCommand++;
                return;
            }
            string npcName = args[1];

        
            bool isSpouse = false;
            if (Game1.player.friendshipData.TryGetValue(npcName, out Friendship friendship) && friendship.Status == FriendshipStatus.Married)
            {
                isSpouse = true;
            }
         

            if (!isSpouse)
            {
                Game1.showRedMessage($"{npcName} is not your spouse, so you can't divorce them.");
                if (evt != null) evt.CurrentCommand++;
                return;
            }

       
            try
            {
                var modEntryType = PolyamoryApi.GetType().Assembly.GetType("PolyamorySweetLove.ModEntry");
                FieldInfo spouseToDivorceField = modEntryType.GetField("spouseToDivorce", BindingFlags.Public | BindingFlags.Static);
                spouseToDivorceField.SetValue(null, npcName);
                Monitor.Log($"Set PolyamorySweetLove.ModEntry.spouseToDivorce to: {npcName}", LogLevel.Info);
            }
            catch (Exception ex)
            {
                Monitor.Log($"Could not set spouseToDivorce: {ex.Message}", LogLevel.Error);
            }

            Game1.player.divorceTonight.Value = true;
            Game1.showGlobalMessage($"Filed for divorce from {npcName}. It will be finalized overnight.");

            if (evt != null)
            {
                evt.CurrentCommand++;
            }
        }

        public static void BreakupCommand(Event evt, string[] args, EventContext ctx)
        {
            Game1.showRedMessage("Breakup command not implemented yet.");
            if (evt != null) { evt.CurrentCommand++; }
        }
    }
}