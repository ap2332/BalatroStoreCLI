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
        var prior=new Map{{"phase","hand"},{"hand",new int[]{1,2}},{"play",new int[0]},{"hands_left",3}};
        var next=new Map(prior);
        next["hands_left"]=2;
        Check(!Completed("play",prior,next),"Same cards during animation");
        next["hand"]=new int[]{3,4};next["play"]=new int[]{1};
        Check(!Completed("play",prior,next),"Cards still in play");
        next["play"]=new int[0];
        Check(Completed("play",prior,next),"Settled hand");
        next["phase"]="game_over";
        Check(Completed("play",prior,next),"Final hand");
        Check(ResolveButton("Right")!=null,"D-pad mapping");
        bool invalidButton=false;
        try{ResolveButton("Guide");}catch{invalidButton=true;}
        Check(invalidButton,"System button must be unavailable");
        Check(Remaining(0)==300000 && Remaining(299999)==1 && Remaining(300000)==0 && Remaining(301000)==0,"Five-minute deadline");
        Check(!Refreshes(StatusOp) && !Refreshes(StopOp) && Refreshes(KeepOp),"Idle refresh policy");
        for(int b=0;b<256;b++){
            bool button=b>=FirstButton && b<FirstButton+Buttons.Length;
            Check(IsButton(b)==button && Refreshes(b)==(button||b==KeepOp),"Unexpected controller opcode");
        }
        Console.WriteLine("{\"ok\":true,\"tested\":\"literal parser, hand plans 1-20, invalid indices, live transitions, pad validation, idle policy, 256 command codes\"}");
    }
}
