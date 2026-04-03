namespace DefaultExiledPluginKit
{
    using Exiled.API.Features;
    public class Plugin : Plugin<Config>
    {
        public override string Name => "DefaultExiledPlugin";
        public override string Prefix => "DEP";
        public override string Author => "mrSashaman";
     
        public override Version Version => new Version(0, 0, 0);

        public override void OnEnabled()
        {
            Exiled.Events.Handlers.Server.WaitingForPlayers += Welcome;
            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            Exiled.Events.Handlers.Server.WaitingForPlayers -= Welcome;

            base.OnEnabled();
        }

        void Welcome()
        {
            Console.WriteLine("HELLO! " + Author);
        }
    }


}
