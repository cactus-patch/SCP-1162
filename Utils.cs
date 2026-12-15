using InventorySystem.Items;
using LabApi.Features.Wrappers;
using MapGeneration;
using UnityEngine;

using Room = LabApi.Features.Wrappers.Room;

namespace SCP1162
{
    
    internal static class Utils
    {
        
        /// <summary>
        /// Calculates the global coords of a point inside a room based on the room type and the location
        /// </summary>
        /// <param name="roomType"></param>
        /// <param name="localPos"></param>
        /// <returns>Vector3</returns>
        public static Vector3 GetGlobalCords(RoomName roomType, Vector3 localPos)
        {
            Room room = Room.Get(roomType).First();

            Quaternion rotation = room.Rotation;
            Vector3 roomPos = room.Position;

            var offsetY = Math.Round(Math.Abs(rotation.eulerAngles.y / 90f));

            return offsetY switch
            {
                0 => new Vector3(roomPos.x + localPos.x, roomPos.y + localPos.y, roomPos.z + localPos.z),
                1 => new Vector3(roomPos.x + localPos.z, roomPos.y + localPos.y, roomPos.z - localPos.x),
                2 => new Vector3(roomPos.x - localPos.x, roomPos.y + localPos.y, roomPos.z - localPos.z),
                3 => new Vector3(roomPos.x - localPos.z, roomPos.y + localPos.y, roomPos.z + localPos.x),
                _ => Vector3.zero
            };
        }

        public static bool isFacilityCard(ItemType itemType)
        {
            return itemType is ItemType.KeycardJanitor or ItemType.KeycardScientist or ItemType.KeycardResearchCoordinator or ItemType.KeycardZoneManager
                or ItemType.KeycardGuard or ItemType.KeycardMTFPrivate or ItemType.KeycardContainmentEngineer or ItemType.KeycardMTFOperative
                or ItemType.KeycardMTFCaptain or ItemType.KeycardFacilityManager;
        }

        public static string GetRoleFromCard(ItemType keycard)
        {
            return keycard switch
            {
                ItemType.KeycardJanitor => "Janitor",
                ItemType.KeycardScientist => "Scientist",
                ItemType.KeycardResearchCoordinator => "Research Coordinator",
                ItemType.KeycardZoneManager => "Zone Manager",
                ItemType.KeycardGuard => "Guard",
                ItemType.KeycardMTFPrivate => "MTF Private",
                ItemType.KeycardContainmentEngineer => "Containment Engineer",
                ItemType.KeycardMTFOperative => "MTF Operative",
                ItemType.KeycardMTFCaptain => "MTF Captain",
                ItemType.KeycardFacilityManager => "Facility Manager",
                ItemType.KeycardChaosInsurgency => "Chaos Insurgency Operative",
                _ => ""
            };
        }
        
        /// <summary>
        /// Retrieves the display name of the specified item type.
        /// </summary>
        /// <param name="item">The <see cref="ItemType"/> for which to retrieve the display name.</param>
        /// <returns>A <see cref="string"/> representing the display name of the specified item type.</returns>
        /// <exception cref="ArgumentException">Thrown if the specified <paramref name="item"/> is not a recognized <see cref="ItemType"/>.</exception>
        public static string GetItemName(ItemType item)
        {
            // ReSharper disable once SwitchExpressionHandlesSomeKnownEnumValuesWithExceptionInDefault
            // ^ Because all the "missing" arms are event items
            return item switch
            {
                ItemType.KeycardJanitor => "Janitor Keycard",
                ItemType.KeycardScientist => "Scientist Keycard",
                ItemType.KeycardResearchCoordinator => "Research Coordinator Keycard",
                ItemType.KeycardZoneManager => "Zone Manager Keycard",
                ItemType.KeycardGuard => "Guard Keycard",
                ItemType.KeycardMTFPrivate => "MTF Private Keycard",
                ItemType.KeycardContainmentEngineer => "Containment Engineer Keycard",
                ItemType.KeycardMTFOperative => "MTF Operative Keycard",
                ItemType.KeycardMTFCaptain => "MTF Captain Keycard",
                ItemType.KeycardFacilityManager => "Facility Manager Keycard",
                ItemType.KeycardChaosInsurgency => "Chaos Insurgency Keycard",
                ItemType.KeycardO5 => "O5 Keycard",
                ItemType.Radio => "Radio",
                ItemType.GunCOM15 => "COM-15",
                ItemType.Medkit => "Medkit",
                ItemType.GrenadeHE => "Grenade",
                ItemType.GrenadeFlash => "Flashbang",
                ItemType.Adrenaline => "Adrenaline",
                ItemType.Painkillers => "Painkillers",
                ItemType.Coin => "American Quarter",
                ItemType.AntiSCP207 => "SCP-207?",
                ItemType.SurfaceAccessPass => "Surface Access Pass",
                _ => "",
            };
        }
    }
}
