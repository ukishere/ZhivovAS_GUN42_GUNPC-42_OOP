using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;
using GamePrototype.Units;

namespace GamePrototype.Utils
{
    abstract class UnitFactory
    {
        public static Unit CreatePlayer(string name)
        {
            var player = new Player(name, 30, 30, 6);
            player.AddItemToInventory(new Weapon(10, 5, "Sword"));
            player.AddItemToInventory(new Armour(10, 15, "Armour"));
            player.AddItemToInventory(new RangedWeapon(5, 5, "RangedWeapon"));
            player.AddItemToInventory(new Glasses(5, 5, "Glasses"));
            player.AddItemToInventory(new HealthPotion("Potion"));
            player.AddItemToInventory(new Grindstone("Grindstone"));
            player.AddItemToInventory(new Ammo("Ammo"));
            player.AddItemToInventory(new Ammo("Ammo"));
            player.AddItemToInventory(new Ammo("Ammo"));

            return player;
        }

        public static Unit CreateGoblinEnemy() => new Goblin(GameConstants.Goblin, 10, 10, 2);
    }

    class UnitFactoryHard : UnitFactory
    {
        public new static Unit CreatePlayer(string name)
        {
            var player = new Player(name, 20, 20, 4);
            player.AddItemToInventory(new Weapon(10, 5, "Sword"));
            player.AddItemToInventory(new Armour(10, 15, "Armour"));
            player.AddItemToInventory(new RangedWeapon(5, 5, "RangedWeapon"));
            player.AddItemToInventory(new Glasses(5, 5, "Glasses"));
            player.AddItemToInventory(new HealthPotion("Potion"));
            player.AddItemToInventory(new Grindstone("Grindstone"));
            player.AddItemToInventory(new Ammo("Ammo"));
            player.AddItemToInventory(new Ammo("Ammo"));
            player.AddItemToInventory(new Ammo("Ammo"));

            return player;
        }

        public new static Unit CreateGoblinEnemy() => new Goblin(GameConstants.Goblin, 20, 20, 4);
        public static Unit CreateOgrEnemy() => new Ogr(GameConstants.Ogr, 30, 30, 6);
    }
}