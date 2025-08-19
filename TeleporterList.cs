using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld.Planet;

namespace TeleporterNetwork
{
    public class TeleporterList
    {
    }
    public class WorldComponent_TeleporterIn : WorldComponent
    {
        public static WorldComponent_TeleporterIn Instance;

        private List<TeleporterPipeInput> teleIn = new List<TeleporterPipeInput>();

        public WorldComponent_TeleporterIn(World world) : base(world) => Instance = this;

        public List<TeleporterPipeInput> TeleIn
        {
            get
            {
                return this.teleIn;
            }
        }
    }

    public class WorldComponent_TeleporterOut : WorldComponent
    {
        public static WorldComponent_TeleporterOut Instance;

        private List<TeleporterPipeOutput> teleOut = new List<TeleporterPipeOutput>();

        public WorldComponent_TeleporterOut(World world) : base(world) => Instance = this;

        public List<TeleporterPipeOutput> TeleOut
        {
            get
            {
                return this.teleOut;
            }
        }
    }
}
