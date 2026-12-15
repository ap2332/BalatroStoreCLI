using System;
using System.Linq;
using Map=System.Collections.Generic.Dictionary<string,object>;
partial class Bal {
    static void RunTests(){
        var table=new Literal("return {[\"foo\"]={[2]=true,[1]=-2.5e3,},}").Parse();
        Check((double)Get(table,"foo.1")==-2500 && (bool)Get(table,"foo.2"),"Literal parsing");
        foreach(string bad in new[]{"return os.execute()","return {} extra","return {[1]=false,[1]=3}","return {"}){
            bool rejected=false;try{new Literal(bad).Parse();}catch{rejected=true;}Check(rejected,"Unsafe literal");
        }
        for(int n=1;n<=20;n++){
            var s=new Map{{"state_id",1},{"hand",new int[n]},{"hands_left",1},{"discards_left",1}};
            var q=json.Deserialize<Map>("{\"op\":\"play\",\"cards\":["+n+"]}");
            var p=Plan(q,s);Check(p.Count==3 && p[1][0]==Position(n,n) && p[2][0]==830,"Action plan");
            foreach(var bad in new[]{new object[]{0},new object[]{n+1},new object[]{1,1},new object[]{"1"},new object[]{1,2,3,4,5,6}}){
                q["cards"]=bad;bool rejected=false;try{Plan(q,s);}catch{rejected=true;}Check(rejected,"Invalid card accepted");
            }
        }
        Console.WriteLine("{\"ok\":true,\"tested\":\"literal parser, hand plans 1-20, invalid indices\"}");
    }
}
