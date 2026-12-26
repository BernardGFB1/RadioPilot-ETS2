#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <cassert>
#include <cstdio>
#include "scssdk_input.h"

static scs_input_event_callback_t callback;
SCSAPI_RESULT capture(const scs_input_device_t* d) {
    assert(d->type==SCS_INPUT_DEVICE_TYPE_semantical && d->input_count==1);
    assert(strcmp(d->inputs->name,"radiotoggle")==0 && d->inputs->value_type==SCS_VALUE_TYPE_bool);
    callback=d->input_event_callback;
    return SCS_RESULT_ok;
}
int main() {
    scs_input_init_params_v100_t init{};
    init.common.game_id="eut2";
    init.register_device=capture;
    assert(scs_input_init(0,&init)==SCS_RESULT_unsupported);
    for(int i=0;i<2;++i) {
        assert(scs_input_init(SCS_INPUT_VERSION_1_00,&init)==SCS_RESULT_ok);
        wchar_t name[96];
        swprintf_s(name,L"Local\\RadioPilot_ETS2_radio_v2_%lu",GetCurrentProcessId());
        HANDLE map=OpenFileMappingW(FILE_MAP_WRITE,FALSE,name);
        assert(map);
        auto* p=static_cast<LONG64*>(MapViewOfFile(map,FILE_MAP_WRITE,0,0,48));
        assert(p);
        auto frame=[](int expected) {
            scs_input_event_t event{};
            assert(callback(&event,1,nullptr)==SCS_RESULT_ok);
            assert(event.input_index==0 && event.value_bool.value==expected);
            assert(callback(&event,0,nullptr)==SCS_RESULT_not_found);
        };
        frame(0);
        auto stamp=p[0]; assert(stamp);
        p[3]=stamp; p[1]=stamp; p[4]=1;
        frame(1); frame(1); assert(p[2]==stamp && p[5]==1);
        frame(1); frame(1);
        p[3]=stamp-2000;
        frame(0); assert(p[5]==0);
        p[3]=stamp; p[1]=stamp-1000; frame(0);
        if (i==0) {
            wchar_t command[128];
            swprintf_s(command,L"build\\Tests.exe --plugin-test %lu",GetCurrentProcessId());
            STARTUPINFOW start{}; start.cb=sizeof(start);
            PROCESS_INFORMATION proc{};
            assert(CreateProcessW(L"build\\Tests.exe",command,nullptr,nullptr,FALSE,CREATE_NO_WINDOW,nullptr,nullptr,&start,&proc));
            int pulses=0; bool held=false;
            for(int j=0;j<400 && WaitForSingleObject(proc.hProcess,10)==WAIT_TIMEOUT;++j) {
                scs_input_event_t out{};
                assert(callback(&out,1,nullptr)==SCS_RESULT_ok);
                if (!held && out.value_bool.value) ++pulses;
                held=out.value_bool.value!=0;
            }
            DWORD status=1;
            assert(GetExitCodeProcess(proc.hProcess,&status) && status==0 && pulses==3 && !held);
            CloseHandle(proc.hThread); CloseHandle(proc.hProcess);
            puts("PASS: RadioPilot C# to native plugin IPC");
        }
        scs_input_shutdown();
        assert(p[0]==0);
        UnmapViewOfFile(p); CloseHandle(map);
    }
    puts("PASS: plugin registration, radio toggle pulse, stale request, reload");
}
