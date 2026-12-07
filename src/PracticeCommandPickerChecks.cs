using System;
using System.IO;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace FleetLab
{
    internal static class PracticeCommandPickerChecks
    {
        static int Word(byte[] b,int at) { return BitConverter.ToInt16(b,at); }
        static List<int[]> Points(PracticeCommandView view)
        {
            var points=new List<int[]>();var keys=new HashSet<int>();
            Action<int,int> add=delegate(int x,int y) { if(x>=0&&x<640&&y>=0&&y<480&&keys.Add(y*640+x))points.Add(new[]{x,y}); };
            foreach(var p in new[]{new[]{0,0},new[]{639,0},new[]{0,479},new[]{639,479},new[]{320,240},new[]{322,243},new[]{324,245},new[]{480,175},new[]{497,174},new[]{498,174},new[]{205,135},new[]{206,135}})add(p[0],p[1]);
            byte[] primary=view.Paint.Primary,secondary=view.Layout.Secondary;
            for(int i=0;i<96;i++)if(primary[i*16+4]!=0)
            {
                int x=Word(primary,i*16+6),y=Word(primary,i*16+8),w=Word(primary,i*16+10),h=primary[i*16+12];
                add(x,y);add(x-1,y);add(x+w-1,y+h-1);add(x+w,y);add(x,y+h);add(x+w/2,y+h/2);add(x,y+11);add(x+w-1,y);add(x,y+h-1);
            }
            for(int j=0;j<22;j++)if(secondary[j*40]!=0)
            { int x=Word(secondary,j*40+2),y=Word(secondary,j*40+4),w=Word(secondary,j*40+6);add(x,y);add(x+w/2,y+8);add(x+w-1,y+15); }
            return points;
        }
        static string Samples(PracticeCommandStudyState state,PracticeCommandView view,List<int[]> points)
        {
            using(var stream=new MemoryStream())using(var writer=new BinaryWriter(stream))
            {
                for(int scale=0;scale<3;scale++)foreach(var p in points)
                {
                    var hit=state.Probe(view,p[0],p[1],scale);
                    writer.Write(scale);writer.Write(p[0]);writer.Write(p[1]);writer.Write(hit.WorldX);writer.Write(hit.WorldY);writer.Write(hit.Code);
                }
                return PracticeScenarioResources.Hash(stream.ToArray());
            }
        }
        static string Sweep(PracticeCommandStudyState state,PracticeCommandView view,int scale)
        {
            using(var sha=SHA256.Create())using(var memory=new MemoryStream(6400))using(var writer=new BinaryWriter(memory))
            {
                for(int y=0;y<480;y++)
                {
                    memory.Position=0;
                    for(int x=0;x<640;x++)
                    { var hit=state.Probe(view,x,y,scale);writer.Write(hit.WorldX);writer.Write(hit.WorldY);writer.Write(hit.Code); }
                    byte[] row=memory.GetBuffer();sha.TransformBlock(row,0,6400,row,0);
                }
                sha.TransformFinalBlock(new byte[0],0,0);return BitConverter.ToString(sha.Hash).Replace("-","");
            }
        }
        internal static void Run(Action<string,Action> check,Func<PracticeCommandStudyState> model)
        {
            for(int bounds=0;bounds<4;bounds++)
            {
                int b=bounds;
                check("Recovered post-render picker matches original boundary samples and full pixel grids / bounds "+b,delegate
                {
                    var state=model();int cases=0,sweeps=0;
                    foreach(string row in PracticeCommandPickerGoldens.Cases)
                    {
                        string[] v=row.Split(','),parts=v[0].Split('-');
                        int profile=int.Parse(parts[0].Substring(1)),options=int.Parse(parts[1].Substring(1)),bound=int.Parse(parts[2].Substring(1));
                        if(bound!=b)continue;
                        var view=state.Build(profile,options,b,parts[3]=="V1",parts[4]=="G1",-1,false);
                        var points=Points(view);
                        if(points.Count!=int.Parse(v[1])||Samples(state,view,points)!=v[2])throw new InvalidDataException(v[0]+" original post-render samples");
                        foreach(string sweep in PracticeCommandPickerGoldens.Sweeps)
                        {
                            string[] w=sweep.Split(',');if(w[0]!=v[0])continue;
                            if(Sweep(state,view,int.Parse(w[1]))!=w[2])throw new InvalidDataException(v[0]+" original whole pick grid");sweeps++;
                        }
                        cases++;
                    }
                    if(cases!=24||sweeps!=8)throw new InvalidDataException("Post-render context matrix");
                });
            }
        }
    }
}
