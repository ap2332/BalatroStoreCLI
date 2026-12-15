using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
using System.Collections.Generic;
using Map=System.Collections.Generic.Dictionary<string,object>;

// Balatro writes a restricted table literal. Never evaluate Lua from a save.
sealed class Literal {
    string s; int i;
    public Literal(string input){s=input;}
    void Space(){while(i<s.Length && Char.IsWhiteSpace(s[i]))i++;}
    bool Eat(char c){Space();if(i>=s.Length || s[i]!=c)return false;i++;return true;}
    void Need(char c){if(!Eat(c))throw new InvalidDataException("Expected "+c+" at "+i);}
    object Value(int depth){
        if(depth>80)throw new InvalidDataException("Table too deep");
        if(Eat('{')){
            Map table=new Map();
            while(!Eat('}')){
                Need('[');string key=Convert.ToString(Value(depth+1),CultureInfo.InvariantCulture);
                Need(']');Need('=');table.Add(key,Value(depth+1));
                if(!Eat(',')){Need('}');break;}
            }
            return table;
        }
        if(Eat('"')){
            var b=new StringBuilder();
            while(i<s.Length){
                char c=s[i++];
                if(c=='"')return b.ToString();
                if(c=='\\'){
                    c=s[i++];
                    if(c>='0'&&c<='9'){
                        int v=c-'0';
                        for(int n=1;n<3 && i<s.Length && Char.IsDigit(s[i]);n++)v=v*10+s[i++]-'0';
                        c=(char)v;
                    }else{
                        int pos="abfnrtv".IndexOf(c);
                        if(pos>=0)c="\a\b\f\n\r\t\v"[pos];
                    }
                }
                b.Append(c);
            }
            throw new InvalidDataException("Incomplete string");
        }
        int start=i;
        while(i<s.Length && ",}] \r\n\t".IndexOf(s[i])<0)i++;
        string word=s.Substring(start,i-start);
        if(word=="true")return true;if(word=="false")return false;if(word=="nil")return null;
        double number;
        if(Double.TryParse(word,NumberStyles.Float,CultureInfo.InvariantCulture,out number)&&!Double.IsInfinity(number)&&!Double.IsNaN(number))return number;
        throw new InvalidDataException("Unsupported value at "+start);
    }
    public Map Parse(){
        if(!s.StartsWith("return ",StringComparison.Ordinal))throw new InvalidDataException("Missing table");
        i=7;var result=Value(0) as Map;Space();
        if(result==null||i!=s.Length)throw new InvalidDataException("Invalid table");
        return result;
    }
}

partial class Bal {
    static JavaScriptSerializer json=new JavaScriptSerializer{MaxJsonLength=8388608};
    static object Get(object obj,string path){
        foreach(var part in path.Split('.')){
            var map=obj as Map;if(map==null||!map.TryGetValue(part,out obj))return null;
        }
        return obj;
    }
    static IEnumerable<FileInfo> Runs(){
        string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"AppData","Local","Packages",Family,"SystemAppData","wgs");
        if(!Directory.Exists(root))yield break;
        foreach(var file in Directory.EnumerateFiles(root,"container.*",SearchOption.AllDirectories)){
            if(new FileInfo(file).Length>1048576)continue;
            byte[] b=File.ReadAllBytes(file);
            if(b.Length<8||BitConverter.ToInt32(b,0)!=4||BitConverter.ToInt32(b,4)!=(b.Length-8)/160)continue;
            for(int i=8;i+160<=b.Length;i+=160){
                if(Encoding.Unicode.GetString(b,i,128).TrimEnd('\0')!="save.jkr")continue;
                var guid=new Guid(b.Skip(i+144).Take(16).ToArray());
                var f=new FileInfo(Path.Combine(Path.GetDirectoryName(file),guid.ToString("N").ToUpperInvariant()));
                if(f.Exists && f.Length>0)yield return f;
            }
        }
    }
    static Map ReadRun(FileInfo file,bool full){
        Check(file.Length<4194304,"Save too large");
        byte[] bytes=File.ReadAllBytes(file.FullName);
        string hash;
        using(var sha=SHA256.Create())hash=BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();
        Map root;
        using(var d=new DeflateStream(new MemoryStream(bytes),CompressionMode.Decompress))
        using(var m=new MemoryStream()){
            var block=new byte[8192];int n;
            while((n=d.Read(block,0,block.Length))>0){
                Check(m.Length+n<=4194304,"Inflated save too large");m.Write(block,0,n);
            }
            root=new Literal(Encoding.UTF8.GetString(m.ToArray())).Parse();
        }
        var game=Get(root,"GAME");var areas=Get(root,"cardAreas") as Map;
        Check(game!=null&&areas!=null,"No saved run");
        var result=new Map();
        result["source"]="wgs_checkpoint";result["live"]=false;result["revision"]=hash;
        result["saved_utc"]=file.LastWriteTimeUtc.ToString("o");
        result["state_id"]=Get(root,"STATE");result["deck"]=Get(root,"BACK.key");
        result["ante"]=Get(game,"round_resets.ante");result["money"]=Get(game,"dollars");
        foreach(string k in "round stake chips won win_ante blind_on_deck".Split())result[k]=Get(game,k);
        foreach(string k in "hands_left discards_left reroll_cost".Split())result[k]=Get(game,"current_round."+k);
        result["blind"]=Get(root,"BLIND");result["blinds"]=Get(game,"round_resets.blind_choices");
        result["tags"]=Get(game,"round_resets.blind_tags");
        result["deck_remaining"]=Get(areas,"deck.config.card_count");
        result["hands"]=Get(game,"hands");
        result["selected"]=null; // Highlight state is not persisted reliably.
        result["hand_limit"]=Get(areas,"hand.config.card_limit");
        result["joker_limit"]=Get(areas,"jokers.config.card_limit");
        result["consumable_limit"]=Get(areas,"consumeables.config.card_limit");
        result["blind_states"]=Get(game,"round_resets.blind_states");
        result["score"]=Get(game,"chips");result["target"]=Get(root,"BLIND.chips");
        result["sort"]=Get(game,"sort");result["vouchers"]=Get(game,"used_vouchers");
        result["phase"]=Phase(Convert.ToInt32(result["state_id"]));
        foreach(string area in "hand jokers consumeables shop_jokers shop_vouchers shop_booster pack_cards play discard".Split()){
            var cards=Get(areas,area+".cards") as Map??new Map();
            result[area=="consumeables"?"consumables":area=="shop_jokers"?"shop":area]=cards.OrderBy(k=>int.Parse(k.Key)).Select(k=>{
                var c=k.Value;
                return new {index=int.Parse(k.Key),id=Get(c,"save_fields.center"),card=Get(c,"save_fields.card"),
                    sort_id=Get(c,"sort_id"),rank=Get(c,"base.value"),suit=Get(c,"base.suit"),name=Get(c,"ability.name"),cost=Get(c,"cost"),
                    sell_cost=Get(c,"sell_cost"),edition=Get(c,"edition"),seal=Get(c,"seal"),debuff=Get(c,"debuff"),
                    facing=Get(c,"facing"),eternal=Get(c,"ability.eternal"),rental=Get(c,"ability.rental"),perishable=Get(c,"ability.perishable")};
            }).ToArray();
        }
        if(full)result["raw"]=root;
        return result;
    }
    static string Phase(int id){
        switch(id){
            case 1:return "hand";
            case 5:return "shop";
            case 7:return "blind_select";
            case 8:return "round_eval";
            default:return "other";
        }
    }
    static Map Latest(bool full){
        var f=Runs().OrderByDescending(x=>x.LastWriteTimeUtc).FirstOrDefault();
        Check(f!=null,"No WGS run found for current user");return ReadRun(f,full);
    }
}
