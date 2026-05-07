using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems
{
    public sealed class Glasses : EquipItem
    {
        public Glasses(uint rangeBonus, uint durability, string name) : base(durability, name) => RangeBonus = rangeBonus;

        public uint RangeBonus { get; }

        public override EquipSlot Slot => EquipSlot.Glasses;
    }
}
