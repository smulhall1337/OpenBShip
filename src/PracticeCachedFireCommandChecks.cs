using System;
using System.IO;

namespace FleetLab {
    internal static class PracticeCachedFireCommandChecks {
        static void Need(bool b,string text) { if(!b)throw new InvalidDataException(text); }
        static string Hash(byte[] b) { return PracticeScenarioResources.Hash(b); }
        static int W(byte[] b,int at) { return BitConverter.ToInt16(b,at); }
        static bool Reject(Action action) { try { action();return false; }catch(NotSupportedException){return true;}catch(InvalidOperationException){return true;}catch(InvalidDataException){return true;} }
        static int Offset(int x,int y) {
            for(int n=0;n<5;n++)if(PracticeCachedFireCommandState.Offsets[n,0]==x&&PracticeCachedFireCommandState.Offsets[n,1]==y)return n;
            throw new InvalidDataException("Independent offset fixture");
        }
        internal static void Run(Action<string,Action> check,string assets) {
            string programs=Path.Combine(Path.GetDirectoryName(assets),"Programs");PracticeCachedFireCommandState original=null;
            check("Cached command1440 supplied original contexts match full input/output queues and callback requests",delegate {
                original=PracticeCachedFireCommandState.Load(programs);int owner=0,blocked=0,enqueued=0,sound=0,refresh=0;
                Need(PracticeCachedFireCommandGoldens.Rows.Length==1441,"Independent native context extent");
                for(int n=0;n<1440;n++) {
                    string[] row=PracticeCachedFireCommandGoldens.Rows[n].Split(',');Need(row.Length==21&&int.Parse(row[0])==n,"Independent command row");
                    var state=original.Prepare(int.Parse(row[1]),int.Parse(row[2]),int.Parse(row[3]),int.Parse(row[4]),Offset(int.Parse(row[5]),int.Parse(row[6])),int.Parse(row[7]));
                    Need(Hash(state.CopyOrders(true))==row[16]&&Hash(state.CopyShips())==row[18]&&Hash(state.CopyFleets())==row[19],"Complete native inputs "+n);
                    var end=state.Apply();var result=end.Result;
                    Need(result.Outcome.ToString()==row[8]&&result.AudioRequests.ToString()==row[9]&&result.SelectedUiRefreshRequests.ToString()==row[10]&&result.InvalidateRequests.ToString()==row[11]&&result.SelectedSlot.ToString()==row[12]&&result.ComputedEnqueueCode.ToString()==row[13],"Native guard/callback/storage protocol "+n);
                    if(result.Outcome==PracticeCachedFireOutcome.EnqueueInvoked)Need(result.LocalX.ToString()==row[14]&&result.LocalY.ToString()==row[15],"Native inverse local coordinates "+n);
                    byte[] after=end.CopyOrders(false),record=new byte[52];Array.Copy(after,175*52,record,0,52);
                    Need(Hash(after)==row[17]&&BitConverter.ToString(record).Replace("-","")==row[20],"Complete native output "+n);
                    Need(!state.Executed&&Hash(state.CopyOrders(true))==row[16]&&Hash(end.CopyShips())==row[18]&&Hash(end.CopyFleets())==row[19]&&result.OpaqueUiWord==0,"Inputs remain independent "+n);
                    if(result.Outcome==PracticeCachedFireOutcome.SameOwner)owner++;else if(result.Outcome==PracticeCachedFireOutcome.LastXOccupied)blocked++;else enqueued++;
                    sound+=result.AudioRequests;refresh+=result.SelectedUiRefreshRequests;
                }
                Need(owner==720&&blocked==240&&enqueued==480&&sound==480&&refresh==160,"Native1440 context summary");
            });
            check("Untouched original512 selected player command queues4,7 with30 rounds and no world advance",delegate {
                Need(original!=null,"Compared original input");string[] row=PracticeCachedFireCommandGoldens.Rows[1440].Split(',');var end=original.Apply();
                Need(original.OriginalInput&&original.Ammo==30&&original.WorldX==394&&original.WorldY==387&&Hash(original.CopyOrders(true))==row[16],"Untouched source512 input");
                Need(Hash(end.CopyOrders(false))==row[17]&&end.Result.Outcome==PracticeCachedFireOutcome.EnqueueInvoked&&end.Result.SelectedSlot==0&&end.Result.LocalX==4&&end.Result.LocalY==7&&end.Result.AudioRequests==1&&end.Result.SelectedUiRefreshRequests==1,"Native untouched command result");
                Need(W(end.CopyShips(),175*268+232)==30&&end.Parent.Current.World.Visit==512&&end.Parent.History.Count==513&&Object.ReferenceEquals(end.Parent,original.Parent)&&!original.Executed,"No stock/time/parent mutation");
            });
            check("Cached guard order raw sentinel duplicate and ammo-zero examples preserve source quirks",delegate {
                Need(original!=null,"Compared original input");
                var hole=original.Prepare(80,18,7,0,0,3).Apply();Need(hole.Result.Outcome==PracticeCachedFireOutcome.LastXOccupied&&hole.Result.AudioRequests==0&&Hash(hole.CopyOrders(true))==Hash(hole.CopyOrders(false)),"Earlier hole does not bypass last X");
                var kindFull=original.Prepare(80,18,7,0,0,7).Apply();Need(kindFull.Result.Outcome==PracticeCachedFireOutcome.LastXOccupied&&kindFull.Result.SelectedUiRefreshRequests==0,"Last X precedes kind reset");
                var noAmmo=original.Prepare(80,18,0,0,0,0).Apply();Need(noAmmo.Result.Outcome==PracticeCachedFireOutcome.EnqueueInvoked&&W(noAmmo.CopyShips(),175*268+232)==0,"Queueing is not stock admission");
                var sentinel=original.Prepare(80,18,7,0,3,0).Apply();Need(sentinel.Result.LocalX==-1&&W(sentinel.CopyOrders(false),175*52+8)==-1&&sentinel.Result.SelectedSlot==0,"Raw empty X still stored");
                var duplicate=original.Prepare(80,18,7,0,0,6).Apply();Need(duplicate.Result.SelectedSlot==1&&W(duplicate.CopyOrders(false),175*52+8)==4&&W(duplicate.CopyOrders(false),175*52+10)==4,"No deduplication in cached branch");
            });
            check("Cached copy reset finite command scope malformed input and unsupported profiles",delegate {
                Need(original!=null,"Compared original input");var state=original.Prepare(80,17,0,1,0,4);var end=state.Apply();var reset=end.Reset();
                Need(!reset.Executed&&reset.Weapon==17&&reset.Ammo==0&&reset.Rotation==1&&reset.QueueProfile==4&&Hash(reset.CopyOrders(true))==Hash(state.CopyOrders(true))&&Object.ReferenceEquals(reset.Parent,state.Parent),"Reset retains applied fixture");
                Need(Reject(delegate{end.Apply();})&&Reject(delegate{original.Prepare(81,18,7,0,0,0);})&&Reject(delegate{original.Prepare(80,31,7,0,0,0);})&&Reject(delegate{original.Prepare(80,18,7,4,0,0);})&&Reject(delegate{original.Prepare(80,18,7,0,5,0);}),"Finite supported profile rejects");
                byte[] b=end.CopyOrders(false);b[0]^=255;Need(Hash(b)!=Hash(end.CopyOrders(false)),"Defensive copied queue");b=end.CopyShips();b[0]^=255;Need(Hash(b)!=Hash(end.CopyShips()),"Defensive copied ships");
                Need(Reject(delegate{PracticeCachedFireCommand.Apply(new byte[1],end.CopyFleets(),end.CopyOrders(true),175,80,394,387,0,18);})&&Reject(delegate{PracticeCachedFireCommand.Apply(end.CopyShips(),end.CopyFleets(),end.CopyOrders(true),175,80,394,387,0,31);}),"Clear malformed/special selector failure");
                Need(original.Original().OriginalInput&&original.Parent.Current.World.Visit==512&&!original.Parent.CanAdvanceAfterImpact,"Original copy and parent512 endpoint retained");
            });
        }
    }
}
