using System;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Security.Principal;
using System.Security.AccessControl;
using System.Threading;
using System.Linq;

partial class Bal {
    const int IdleMs=300000;
    const byte StatusOp=0, KeepOp=1, StopOp=2, FirstButton=10;
    static readonly string[] Buttons="Up Down Left Right A B X Y LeftShoulder RightShoulder Start Back".Split();
    static string Endpoint(){
        return "BalatroStoreCLI-pad-v1-"+WindowsIdentity.GetCurrent().User.Value+"-"+Process.GetCurrentProcess().SessionId;
    }
    static int Remaining(long elapsed){return (int)Math.Max(0,IdleMs-elapsed);}
    static bool IsButton(int op){return op>=FirstButton && op<FirstButton+Buttons.Length;}
    static bool Refreshes(int op){return op==KeepOp||IsButton(op);}
    static int ServePad(){
        // One device owner per Windows user and logon session, independent of CLI lifetime.
        bool created;
        using(var gate=new Mutex(true,@"Local\"+Endpoint(),out created)){
            if(!created)return 0;
            var acl=new PipeSecurity();
            acl.SetAccessRuleProtection(true,false);
            acl.AddAccessRule(new PipeAccessRule(WindowsIdentity.GetCurrent().User,PipeAccessRights.FullControl,AccessControlType.Allow));
            var idle=Stopwatch.StartNew();
            int pid=Process.GetCurrentProcess().Id;
            while(Remaining(idle.ElapsedMilliseconds)>0){
                using(var pipe=new NamedPipeServerStream(Endpoint(),PipeDirection.InOut,1,PipeTransmissionMode.Byte,PipeOptions.Asynchronous,128,128,acl)){
                    var pending=pipe.BeginWaitForConnection(null,null);
                    using(var wait=pending.AsyncWaitHandle){
                        if(!wait.WaitOne(Remaining(idle.ElapsedMilliseconds)))break;
                        pipe.EndWaitForConnection(pending);
                    }
                    try{
                        byte[] b=new byte[1];
                        var read=pipe.ReadAsync(b,0,1);
                        if(!read.Wait(Math.Min(1000,Remaining(idle.ElapsedMilliseconds)))||read.Result!=1)continue;
                        byte op=b[0];
                        bool stop=op==StopOp;
                        string error="";
                        try{
                            if(Refreshes(op)){
                                InputInfo();
                                if(pad==null)OpenDevice();
                                if(IsButton(op)){
                                    Check(!IsIconic(win)&&GetAsyncKeyState(27)>=0,"Minimized or cancelled");
                                    var key=ResolveButton(Buttons[op-FirstButton]);
                                    try{pad.SetButtonState(key,true);Thread.Sleep(90);}
                                    finally{pad.SetButtonState(key,false);}
                                }
                                idle.Restart();
                            }else if(stop)ReleasePad();
                            else Check(op==StatusOp,"Unknown request");
                        }catch(Exception e){error=e.Message;stop=true;}
                        var output=new BinaryWriter(pipe);
                        output.Write(pid);output.Write(pad==null?0:Remaining(idle.ElapsedMilliseconds));
                        output.Write(error.Length>200?error.Substring(0,200):error);output.Flush();
                        if(stop||pad==null)break;
                    }catch(IOException){ }
                    catch(AggregateException){ }
                }
            }
            ReleasePad();
        }
        return 0;
    }
    static void StartHost(){
        var exe=System.Reflection.Assembly.GetExecutingAssembly().Location;
        var info=new ProcessStartInfo(exe,"--pad-host"){
            CreateNoWindow=true,UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(exe),
            RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true
        };
        using(var child=Process.Start(info)){child.StandardInput.Close();}
    }
    static object PadCall(byte op){
        bool start=Refreshes(op);
        using(var pipe=new NamedPipeClientStream(".",Endpoint(),PipeDirection.InOut,PipeOptions.Asynchronous,TokenImpersonationLevel.Identification)){
            try{pipe.Connect(150);}
            catch(TimeoutException){
                if(!start)return new{connected=false,remaining_ms=0};
                StartHost();pipe.Connect(4000);
            }
            // A lost reply must not cause a button to be pressed twice.
            pipe.WriteByte(op);pipe.Flush();
            var reply=System.Threading.Tasks.Task.Run(()=>{
                var input=new BinaryReader(pipe);
                int id=input.ReadInt32(),remaining=input.ReadInt32();
                string error=input.ReadString();Check(error=="",error);
                return new{connected=remaining>0,host_pid=id,remaining_ms=remaining,idle_timeout_ms=IdleMs};
            });
            Check(System.Threading.Tasks.Task.WaitAny(new System.Threading.Tasks.Task[]{reply},7000)==0,"Controller reply timed out. Check live state before retrying.");
            return reply.GetAwaiter().GetResult();
        }
    }
}
