using System;
using System.IO;
using System.Drawing;

namespace FleetLab
{
    // The UI/input leaf and world continuation are separate copied comparisons.
    // Match their complete shared pools before offering the existing world view.
    internal sealed class PracticeInputStudyModel
    {
        readonly byte[] ships,fleets,orders,timed,primary,secondary,text,names,font,icons,radar,box;
        readonly string rosterGraphics;
        internal readonly PracticeScenarioCallerState Parent;
        internal readonly Color[] Palette;
        static byte[] Read(string directory,string name,int length,string hash)
        {
            byte[] b=File.ReadAllBytes(Path.Combine(directory,name));
            if(b.Length!=length||PracticeScenarioResources.Hash(b)!=hash)
                throw new InvalidDataException("Source input resource differs: "+name+". Rerun Setup with the supported original folder.");
            return b;
        }
        internal static PracticeInputStudyModel Load(string assets)
        { return new PracticeInputStudyModel(assets,PracticePlayerFireState.Load(Path.Combine(Path.GetDirectoryName(assets),"Programs"))); }
        internal PracticeInputStudyModel(string assets,PracticePlayerFireState original)
        {
            if(original==null)throw new ArgumentNullException("original");Parent=original.Parent;
            ships=original.Copy("Ships",true);fleets=original.Copy("Fleets",true);orders=original.Copy("PrimaryOrders",true);timed=original.Copy("Timed",true);
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs"),graphics=Path.Combine(assets,"Graphics");
            rosterGraphics=graphics;
            primary=Read(programs,"CommandControls.seqbin",1536,"AEED58C58BC5B1150E3B6C702CA805E212B6C584EB6F25BCD17331AF04B24516");
            secondary=Read(programs,"CommandCaptions.seqbin",880,"1DA9F4F0A5C3A60BF9A761FE62329DA140DD9BF553C47D679C856E9DADABB497");
            text=Read(programs,"CommandText.seqbin",4608,"64A785C57800A007752DF53758F86BEC562CFF01B585B8A568CAC986E23FFD15");
            names=File.ReadAllBytes(Path.Combine(programs,"MessageShipNames.seqbin"));
            font=Read(graphics,"GAMEFONT.SPH",61710,"4BB32B7678CEBE96935D0C509CC76F121AD92BE022F6BC4E94E606AE07103527");
            icons=Read(graphics,"BIGICONS.SPH",63490,"B0FE061FE2DB934869C589D8D8D3AF8E69A447974B503D24267704548FB59A90");
            radar=Read(graphics,"NEWRAD.SPH",65663,"391353CA82740E29F058B15FC046D7E35BB0F3B3131EBC28CA7CC82CBE0A1F40");
            box=Read(graphics,"MENUBOX.SPH",1422,"55D25E84BBED5279554F2CA9E3793206BA6FAF8B0A926A7E3E9E13E48FB9B7DD");
            Palette=ClassicPalette.Gameplay(File.ReadAllBytes(Path.Combine(graphics,"ISLAND.COL")));
        }
        internal PracticeInputUiState Create(bool near,int scale,bool popup)
        { return new PracticeInputUiState(ships,fleets,orders,timed,primary,secondary,text,names,font,icons,radar,box,near,scale,popup); }
        internal static PracticeInputUiState Advance(PracticeInputUiState state,int variant,bool moveOntoGui)
        {
            if(state==null)throw new ArgumentNullException("state");if(variant<0||variant>1)throw new ArgumentOutOfRangeException("variant");
            int[,] xs={{322,323},{324,325},{346,369}},ys={{243,243},{245,244},{289,289}};
            bool gui=moveOntoGui&&state.NextStep>=2;
            return state.AdvanceAt(gui?488:xs[state.Scale,variant],gui?404:ys[state.Scale,variant]);
        }
        internal PracticeFleetSelectionStudyModel CreateFleetSelectionStudy()
        {
            byte[] icons=Read(rosterGraphics,"ICONS01.SPH",53972,"664CB47602ABA32690799ED67405636100284D952D07FDCA5D372D93CFECABF1");
            return new PracticeFleetSelectionStudyModel(new PracticeRosterStudyModel(CreateWeaponStudy(),icons),icons,font,radar,box,text,names);
        }
        internal PracticeRosterStudyModel CreateRosterStudy()
        { return new PracticeRosterStudyModel(CreateWeaponStudy(),Read(rosterGraphics,"ICONS01.SPH",53972,"664CB47602ABA32690799ED67405636100284D952D07FDCA5D372D93CFECABF1")); }
        internal PracticeWeaponStudyModel CreateWeaponStudy()
        { return new PracticeWeaponStudyModel(this,orders,font,radar,box,text,names); }
        internal PracticeQueuedStudyModel CreateQueuedStudy()
        { return new PracticeQueuedStudyModel(this,font,radar,box,text,names); }
        internal PracticePlayerFlightHistory MatchedWorld(PracticeInputUiState state)
        {
            if(state==null||state.CanAdvance)throw new InvalidOperationException("Complete all four input polls first.");
            var world=new PracticePlayerFlightHistory(Parent,state.Near);
            foreach(string n in new[]{"Ships","Fleets","PrimaryOrders","Timed"})
                if(PracticeInputUiState.Hash(state.Copy(n))!=PracticeScenarioResources.Hash(world.Caller.Current.World.CopyRegion(n)))
                    throw new InvalidDataException("Input/world copied pool does not match: "+n);
            return world;
        }
    }
}
