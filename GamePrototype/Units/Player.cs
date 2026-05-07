using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;
using GamePrototype.Utils;
using System.Data.SqlTypes;
using System.Text;

namespace GamePrototype.Units
{
    public sealed class Player : Unit
    {
        private readonly Dictionary<EquipSlot, EquipItem> _equipment = new();

        public Player(string name, uint health, uint maxHealth, uint baseDamage) : base(name, health, maxHealth, baseDamage)
        {            
        }

        public override void ApplyDamageToWeapon()
        {
            if (_equipment.TryGetValue(EquipSlot.Weapon, out var item) && item is Weapon weapon) 
            {
                weapon.ReduceDurability(1);
                Console.WriteLine($"{Name}'s {weapon.Name} durability is now {weapon.Durability}/{weapon.MaxDurability}");
                if (weapon.Durability == 0) 
                {
                    Item grindstone = ItemSearch("Grindstone");
                    if (grindstone != null && grindstone is Grindstone grindstoneItem) 
                    {
                        UseEconomicItem(grindstoneItem);
                    }
                }
            }
        }

        public override void ApplyDamageToArmour()
        {
            if (_equipment.TryGetValue(EquipSlot.Armour, out var item) && item is Armour armour) 
            {
                armour.ReduceDurability(1);
                Console.WriteLine($"{Name}'s {armour.Name} durability is now {armour.Durability}/{armour.MaxDurability}");
                if (armour.Durability == 0) 
                {
                    _equipment.Remove(EquipSlot.Armour);
                    Console.WriteLine($"{Name}'s {armour.Name} broke");
                }
            }
        }

        public override uint GetUnitDamage(string attackType)
        {
            if (attackType == "Ranged") 
            {
                if (_equipment.TryGetValue(EquipSlot.RangedWeapon, out var rangedItem) && rangedItem is RangedWeapon rangedWeapon) 
                {
                    Item ammo = ItemSearch("Ammo");
                    if (ammo != null && ammo is Ammo ammoItem) 
                    {
                        Inventory.TryRemove(ammo);
                        if (_equipment.TryGetValue(EquipSlot.Glasses, out var glassesItem) && glassesItem is Glasses glasses) 
                        {
                            Console.WriteLine($"You used ranged weapon with glasses, your damage is {BaseDamage} + {rangedWeapon.Damage} + {glasses.RangeBonus}");
                            return BaseDamage + rangedWeapon.Damage + glasses.RangeBonus;
                        }
                        else 
                        {
                            Console.WriteLine($"You used ranged weapon, your damage is {BaseDamage} + {rangedWeapon.Damage}");
                            return BaseDamage + rangedWeapon.Damage;
                        }
                    }
                    else 
                    {
                        Console.WriteLine("No ammo left (you hit with base damage)");
                        return BaseDamage;
                    }
                }
                Console.WriteLine("No ranged weapon equipped, using base damage");
                return BaseDamage;
            }
            else if (attackType == "Melee")
            {
                if (_equipment.TryGetValue(EquipSlot.Weapon, out var item) && item is Weapon weapon) 
                {
                    return BaseDamage + weapon.Damage;
                }
                Console.WriteLine("No melee weapon equipped, using base damage");
                return BaseDamage;
            }
            else 
                return BaseDamage;
        }

        public override void HandleCombatComplete()
        {
            Item healthPotion = ItemSearch("Potion");
            if (healthPotion != null && healthPotion is HealthPotion healthPotionItem) 
            {
                Console.WriteLine($"If you want to use a health potion press y");
                if (Console.ReadLine()?.ToLower() == "y")
                {
                    UseEconomicItem(healthPotionItem);  
                }   
            }
            
            Item grindstone = ItemSearch("Grindstone");
            if (grindstone != null && grindstone is Grindstone grindstoneItem) 
            {
                Console.WriteLine($"If you want to use a grindstone press y");
                if (Console.ReadLine()?.ToLower() == "y")
                {
                    UseEconomicItem(grindstoneItem);  
                }   
            }
        }

        public Item ItemSearch(string itemName)
        {
            var items = Inventory.Items;
            for (int i = 0; i < items.Count; i++) 
            {
                if (items[i].Name == itemName) 
                {
                    return items[i];
                }
            }
            return null;
        }

        public override void AddItemToInventory(Item item)
        {
            if (item is EquipItem equipItem && _equipment.TryAdd(equipItem.Slot, equipItem)) 
            {
                // Item was equipped
                return;
            }
            base.AddItemToInventory(item);
        }

        private void UseEconomicItem(EconomicItem economicItem)
        {
            if (economicItem is HealthPotion healthPotion) 
            {
                Health += healthPotion.HealthRestore;
                if (Health > MaxHealth) Health = MaxHealth;
                Console.WriteLine($"Health potion used on {Name}, health is now {Health}/{MaxHealth}");
                Inventory.TryRemove(healthPotion);
            }

            if (economicItem is Grindstone grindstone)
            {
                if (_equipment.TryGetValue(EquipSlot.Weapon, out var item) && item is Weapon weapon) 
                {
                    weapon.Repair(grindstone.Strength);
                    Console.WriteLine($"Grindstone used on {weapon.Name}, durability is now {weapon.Durability}/{weapon.MaxDurability}");
                    Inventory.TryRemove(grindstone);                
                }
            }
        }

        protected override uint CalculateAppliedDamage(uint damage)
        {
            if (_equipment.TryGetValue(EquipSlot.Armour, out var item) && item is Armour armour) 
            {
                damage -= (uint)(damage * (armour.Defence / 100f));
            }
            return damage;
        }

        public override string ToString()
        {
            var builder = new StringBuilder();
            builder.AppendLine(Name);
            builder.AppendLine($"Health {Health}/{MaxHealth}");
            builder.AppendLine("Loot:");
            var items = Inventory.Items;
            for (int i = 0; i < items.Count; i++) 
            {
                builder.AppendLine($"[{items[i].Name}] : {items[i].Amount}");
            }
            return builder.ToString();
        }
    }
}