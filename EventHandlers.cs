using AdminToys;
using CustomPlayerEffects;
using InventorySystem;
using InventorySystem.Items;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Wrappers;
using MEC;
using PlayerRoles;
using UnityEngine;
using YamlDotNet.Serialization;
using Interact = LabApi.Events.Handlers.PlayerEvents;
using Logger = LabApi.Features.Console.Logger;
using Player = LabApi.Features.Wrappers.Player;
using PrimitiveObjectToy = LabApi.Features.Wrappers.PrimitiveObjectToy;
using Random = System.Random;
using Room = LabApi.Features.Wrappers.Room;
using Server = LabApi.Events.Handlers.ServerEvents;

namespace SCP1162
{
    public enum Organs
    {
        Heart,
        Hands,
        Liver,
        Kidney,
        Appendix,
        
    }
    
    public class EventHandler : CustomEventsHandler
    {
        private static Config _config => Scp1162.Instance.Config;

        internal EventHandler()
        {
            Server.RoundStarted += OnRoundStarted;
            Interact.InteractedToy += OnPlayerUsedToy;
        }

        ~EventHandler()
        {
            Server.RoundStarted -= OnRoundStarted;
            Interact.InteractedToy -= OnPlayerUsedToy;

            _interactable?.Destroy();
            _visible?.Destroy();
        }
        
        private readonly static ItemType[] Fallback =
        [
            ItemType.KeycardJanitor,
            ItemType.KeycardZoneManager,
            ItemType.KeycardScientist,
            ItemType.KeycardContainmentEngineer,
            ItemType.KeycardResearchCoordinator,
            ItemType.KeycardMTFPrivate,
            ItemType.KeycardMTFOperative,
            ItemType.KeycardMTFCaptain,
            ItemType.KeycardFacilityManager,
            ItemType.KeycardChaosInsurgency,
            ItemType.KeycardO5,
            ItemType.SurfaceAccessPass,
            ItemType.Painkillers,
            ItemType.Medkit,
            ItemType.Adrenaline,
            ItemType.SCP500,
            ItemType.SCP207,
            ItemType.AntiSCP207,
            ItemType.GrenadeHE,
            ItemType.GrenadeFlash,
            ItemType.Coin,
            ItemType.Flashlight,
            ItemType.Radio,
        ];

        /// <summary>
        /// I didn't know what to name it, but this is the strings to use when someone receives a "familiar" keycard
        /// </summary>
        private readonly static FamiliarKeycard[] BaseRules =
        [
            new() {hint = "Wait. This Keycard looks familiar", isValid = true},
            new() {hint = "Why does the {0} have my name on it?", isValid = true},
            new() {hint = "I dont remember ever having this Keycard", isValid = true},
            new() {hint = "Was I a {0} before this?" , isValid = true}, // Meant for D-class finding a Facility card (excludes O5 card and Chaos card)
            new() {hint = "The O5 council lied to me", isValid = true},
            new() {hint = "THEY LIED THEY LIED THEY LIED THEY LIED THEY LIED THEY LIED THEY LIED THEY LIED THEY LIED THEY LIED THEY LIED", isValid = true}, // this should be very quick
        ];
        
        private Dictionary<Player, FamiliarKeycard[]> _playerRules = new();

        private readonly string[] stealsYourLiver =
        [
            // Heart
            "After taking your hand out of SCP-1162 you notice its harder to breath",
            "You remove your hand from SCP-1162 and notice you are light headed",
            "You reach into SCP-1162 and feel your heart stop...",
            // Lung
            "You take your hand out of SCP-1162 and notice its harder to breath",
            "temp_Lung_2",
            "temp_Lung_3",
            // Liver
            "temp_Liver_1",
            "temp_Liver_2",
            "temp_Liver_3",
            // Kidney
            "temp_Kidney_1",
            "temp_Kidney_2",
            "temp_Kidney_3",
            // Appendix
            "temp_Appendix_1",
            "temp_Appendix_2",
            "temp_Appendix_3"
        ];

        private readonly ItemType[] _pool = _config.Pool ?? Fallback;
        [YamlIgnore] private readonly Random _rng = new();

        private InteractableToy? _interactable;
        private PrimitiveObjectToy? _visible;

        private void OnRoundStarted()
        {
            Room room = Room.Get(_config.RoomName).First();
            Vector3 position = Utils.GetGlobalCords(_config.RoomName, new Vector3(16.68f, 11.43f, 8.11f));
            Quaternion rotation = room.Rotation;
            Vector3 scale = new(2f, _config.Vertical, 2f);
            
            _interactable = InteractableToy.Create(room.Transform);
            if (_interactable is null)
            {
                Logger.Error("Interactable is null");
                return;
            }
            _interactable.Position = position;
            _interactable.Rotation = rotation;
            _interactable.Scale = scale;
            _interactable.IsStatic = true;
            _interactable.InteractionDuration = 0.5f;

            

            // ReSharper disable once NullCoalescingConditionIsAlwaysNotNullAccordingToAPIContract
            _visible = PrimitiveObjectToy.Create(room.Transform);
            if (_visible is null)
            {
                Logger.Error("_visible (The black part of 1162) was null!");
                return;
            }
            _visible.Position = position + new Vector3(0, .2f ,0);
            _visible.Rotation = rotation;
            _visible.Scale = scale;
            _visible.Parent = room.Transform;
            _visible.Color = new Color(0, 0, 0);
            _visible.Flags = PrimitiveFlags.Visible;
            _visible.Type = PrimitiveToyType.Sphere;
            _visible.IsStatic = true;
            
            _interactable.Spawn();
            _visible.Spawn();
        }

        private FamiliarKeycard[] GetRules(Player player)
        {
            if(!_playerRules.TryGetValue(player, out FamiliarKeycard[]? rules))
            {
                rules = (FamiliarKeycard[])BaseRules.Clone();
                _playerRules[player] = rules;
            }
            return rules;
        }
        
        private void OnPlayerUsedToy(PlayerInteractedToyEventArgs ev)
        {
            if (ev.Interactable == _interactable)
            {
                GambleDec(ev.Player.CurrentItem, ev.Player);
            }
        }
        
        private void GambleDec(Item? item, Player player)
        {
            if (player.Team != Team.SCPs && !player.IsDisarmed)
            {
                try
                {
                    if (item == null)
                    {
                        if (_config.loseBodyParts)
                        {
                            NullGamble(player);
                        }
                        else
                        {
                            player.EnableEffect<SeveredHands>();
                            player.SendHint("You insert your hands into SCP-1162 and lose feeling in them.", 10f);
                            player.SendHitMarker(2f);  
                        }
                    }
                    
                    else if (item.Category is ItemCategory.SCPItem or ItemCategory.SpecialWeapon)
                    {
                        player.SendHint("You put " + Utils.GetItemName(item.Type) + " in and SCP-1162 just spits it back out", 7.5f);
                    }
                    else
                    {
                        if (item.Type is ItemType.SCP330)
                        {
                            player.SendHint("You put an SCP-330-1 instance in and SCP-1162 just spits it back out", 7.5f);
                            return;
                        }
                        Gamble(player);
                        
                    }
                }
                catch (Exception ex)
                {
                    player.CurrentItem = null;
                    Logger.Error(ex.Message);
                    Logger.Error(ex.Source);
                }
            }
        }

        private void Gamble(Player player)
        {
            Inventory _inv = player.Inventory;
            ItemType item = _inv.CurInstance.ItemTypeId;
            player.RemoveItem(item);
            
            if (_rng.NextDouble() < _config.LossChance)
            {
                player.SendHint($"You insert {Utils.GetItemName(item)} and get nothing in return");
                return;
            }
            // ReSharper disable once InconsistentNaming
            var _temp = _rng.Next(0, _pool.Length);
            Item newItem = player.AddItem(_pool[_temp])!;
            if (newItem is KeycardItem keycard && _rng.NextDouble() > _config.KeycardChance)
            {
                familiarGamble(player, keycard);
            }
            
            if (newItem.Type == ItemType.SCP207 || newItem.Type == ItemType.AntiSCP207 && ColaCheck(player))
            {
                Gamble(player);
                // The chances of this SOF is so small I could win the lottery before it (should) happen
                return;
            }
            
            player.AddItem(newItem.Type);
            player.SendHint($"You got {Utils.GetItemName(_pool[_temp])} from SCP-1162", 7.5f);
            player.CurrentItem = newItem;
        }

        /// <summary>
        /// When a player gambles without an item
        /// </summary>
        /// <param name="player"></param>
        private void NullGamble(Player player)
        {
            var punishment = _rng.Next(Enum.GetNames(typeof(Organs)).Length);
            var text = stealsYourLiver[_rng.Next(1, 4) * punishment];
            player.SendHint(text);
            switch (punishment)
            {
                case 0:
                    player.EnableEffect<Bleeding>(duration: 100f);
                    Timing.CallDelayed(10f, () => player.Kill("You are Heartless (pun intended :])"));
                    break;
                case 1:
                    player.EnableEffect<Exhausted>();
                    break;
                case 2:
                    Timing.CallDelayed(25f, () => player.EnableEffect<Poisoned>());
                    break;
                case 3:
                case 4:
                    break;
                    
            }
        }

        /// <summary>
        ///  When a player gambles and gets a familiar Item (Keycard)
        /// </summary>
        /// <param name="player">The Player whom the card "belongs" to.</param>
        /// <param name="item">Must be a <see cref = "KeycardItem"/> for the player to recognize it.</param>
        private void familiarGamble(Player player, Item item)
        {
            int numValid = 0;
            FamiliarKeycard[] rules = GetRules(player);
            // Just to double-check if it's a keycard because I'm kinda stupid sometimes
            if (item is not KeycardItem || !Utils.isFacilityCard(item.Type))
            {
                Logger.Error($"{item} is not a KeycardItem and thus can not be used");
                return;
            }

            string keycardName = Utils.GetItemName(item.Type);
            switch (item.Type)
            {
                case ItemType.KeycardChaosInsurgency:
                    rules[0].isValid = false;
                    rules[1].isValid = true;
                    rules[2].isValid = false;
                    rules[3].isValid = true;
                    rules[4].isValid = false;
                    numValid = rules.Count(x => x.isValid);
                    break;
                case ItemType.KeycardJanitor:
                case ItemType.KeycardScientist:
                case ItemType.KeycardResearchCoordinator:
                case ItemType.KeycardZoneManager:
                case ItemType.KeycardGuard:
                case ItemType.KeycardMTFPrivate:
                case ItemType.KeycardContainmentEngineer:
                case ItemType.KeycardMTFOperative:
                case ItemType.KeycardMTFCaptain:
                case ItemType.KeycardFacilityManager:
                    rules.Where(x => x.isValid).ToList().ForEach(x => x.isValid = true);
                    numValid = rules.Count(x => x.isValid);
                    break;
                default:
                    Logger.Warn($"Item {item.Type} was passed into familiarGamble() [line: 271 | SCP1162/EventHandler.cs]");
                    break;
            }
            player.SendHint(string.Format(rules[_rng.Next(numValid)].hint, keycardName));
        }

        private bool ColaCheck(Player player)
        {
            InventoryItemLoader.TryGetItem(ItemType.SCP207, out ItemBase? HasCola);
            InventoryItemLoader.TryGetItem(ItemType.AntiSCP207, out ItemBase? HasAntiCola);
            return player.Inventory.UserInventory.Items.ContainsValue(HasCola) || player.Inventory.UserInventory.Items.ContainsValue(HasAntiCola);
        }
    }
}