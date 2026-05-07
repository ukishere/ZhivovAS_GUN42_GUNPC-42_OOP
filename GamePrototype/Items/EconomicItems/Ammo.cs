namespace GamePrototype.Items.EconomicItems
{
    public sealed class Ammo : EconomicItem
    {
        public override bool Stackable => true;

        public Ammo(string name) : base(name)
        {
        }    
    }
}
