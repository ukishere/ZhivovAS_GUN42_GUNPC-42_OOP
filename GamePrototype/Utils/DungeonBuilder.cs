using GamePrototype.Dungeon;
using GamePrototype.Items.EconomicItems;

namespace GamePrototype.Utils
{
    abstract class DungeonBuilder
    {
        public static DungeonRoom BuildDungeon()
        {
            var enter = new DungeonRoom("Enter");
            var monsterRoom = new DungeonRoom("Monster", UnitFactory.CreateGoblinEnemy());
            var emptyRoom = new DungeonRoom("Empty");
            var lootRoom = new DungeonRoom("Loot1", new Gold());
            var lootStoneRoom = new DungeonRoom("Loot1", new Grindstone("Grindstone"));
            var finalRoom = new DungeonRoom("Final", new Grindstone("Grindstone"));

            enter.TrySetDirection(Direction.Right, monsterRoom);
            enter.TrySetDirection(Direction.Left, emptyRoom);

            monsterRoom.TrySetDirection(Direction.Forward, lootRoom);
            monsterRoom.TrySetDirection(Direction.Left, emptyRoom);

            emptyRoom.TrySetDirection(Direction.Forward, lootStoneRoom);

            lootRoom.TrySetDirection(Direction.Forward, finalRoom);
            lootStoneRoom.TrySetDirection(Direction.Forward, finalRoom);

            return enter;
        }
    }

    class DungeonBuilderHard : DungeonBuilder
    {
        public new static DungeonRoom BuildDungeon()
        {
            var enter = new DungeonRoom("Enter");
            var GoblinRoom = new DungeonRoom("First Monster", UnitFactoryHard.CreateGoblinEnemy());
            var OgrRoom = new DungeonRoom("Second Monster", UnitFactoryHard.CreateOgrEnemy());
            var emptyRoom = new DungeonRoom("Empty");
            var lootRoom = new DungeonRoom("Loot1", new Gold());
            var lootStoneRoom = new DungeonRoom("Loot1", new Grindstone("Grindstone"));
            var finalRoom = new DungeonRoom("Final", new Grindstone("Grindstone"));

            enter.TrySetDirection(Direction.Right, GoblinRoom);
            enter.TrySetDirection(Direction.Left, OgrRoom);

            GoblinRoom.TrySetDirection(Direction.Forward, lootRoom);
            GoblinRoom.TrySetDirection(Direction.Right, emptyRoom);

            OgrRoom.TrySetDirection(Direction.Forward, lootStoneRoom);
            OgrRoom.TrySetDirection(Direction.Left, emptyRoom);

            emptyRoom.TrySetDirection(Direction.Forward, lootStoneRoom);

            lootRoom.TrySetDirection(Direction.Forward, lootStoneRoom);
            
            lootStoneRoom.TrySetDirection(Direction.Forward, finalRoom);

            return enter;
        }
    }
}
