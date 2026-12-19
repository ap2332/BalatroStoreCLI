$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
if(Get-Process love -ErrorAction SilentlyContinue){throw 'Close Balatro before using this launcher.'}
$key='SDL_JOYSTICK_ALLOW_BACKGROUND_EVENTS'
$old=[Environment]::GetEnvironmentVariable($key,'User')
try {
    [Environment]::SetEnvironmentVariable($key,'1','User')
    Start-Sleep 1
    Start-Process explorer.exe 'shell:AppsFolder\PlayStack.Balatro_3wcqaesafpzfy!Balatro'
    for($i=0;$i -lt 30;$i++){
        Start-Sleep 1
        if((.\bal.exe status|ConvertFrom-Json).running){break}
    }
    if($i -eq 30){throw 'Game did not launch in time'}
} finally {
    if($null -eq $old){
        [Environment]::SetEnvironmentVariable($key,'','User')
        if([Environment]::GetEnvironmentVariable($key,'User') -eq ''){
            Remove-ItemProperty -LiteralPath HKCU:\Environment -Name $key
        }
    }else{[Environment]::SetEnvironmentVariable($key,$old,'User')}
    if([Environment]::GetEnvironmentVariable($key,'User') -ne $old){throw 'Check SDL_JOYSTICK_ALLOW_BACKGROUND_EVENTS restoration'}
}
