#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <cstdio>
#include <cstring>
#include "scssdk_input.h"
#include "eurotrucks2/scssdk_eut2.h"

namespace {
    // The rising edge toggles radio power. Its steady state is also read
    // by the four modifier expressions in controls.sii.
    struct Link {
        LONG64 heartbeat, requested, acknowledged, client, command, music;
    };
    static_assert(sizeof(Link)==48);
    HANDLE mapping = nullptr;
    Link* link = nullptr;
    bool high = false, target = false;
    LONG64 active = 0;
    int phase = 0;
    SCSAPI_RESULT poll(scs_input_event_t* event, scs_u32_t flags, scs_context_t) {
        if (!(flags & SCS_INPUT_EVENT_CALLBACK_FLAG_first_in_frame)) return SCS_RESULT_not_found;
        const LONG64 now = GetTickCount64();
        InterlockedExchange64(&link->heartbeat, now);
        const auto client=InterlockedCompareExchange64(&link->client,0,0);
        if (client<=0 || client>now+50 || now-client>1500) {
            active=0; high=target=false;
            InterlockedExchange64(&link->requested,0);
            InterlockedExchange64(&link->music,0);
        } else if (!active) {
            const auto request=InterlockedExchange64(&link->requested,0);
            const auto command=link->command; // 0 radio, 1 streaming, 2 correct radio power
            if (request>0 && request<=now+50 && now-request<=500 && command>=0 && command<=2) {
                active=request;
                target=command==2 ? high : command==1;
                phase=(command!=2 && high==target) ? 2 : high ? 0 : 1;
            }
        }
        // A switch back to radio needs a release and a fresh pulse. Acknowledge
        // only after the stable value has been presented to the game.
        if (active) {
            if (phase==0) { high=false; phase=1; }
            else if (phase==1) { high=true; phase=2; }
            else {
                high=target;
                InterlockedExchange64(&link->music,high?1:0);
                InterlockedExchange64(&link->acknowledged,active);
                active=0;
            }
        }
        event->input_index = 0;
        event->value_bool.value = high ? 1 : 0;
        return SCS_RESULT_ok;
    }
}

SCSAPI_VOID scs_input_shutdown() {
    if (link) {
        InterlockedExchange64(&link->heartbeat,0);
        UnmapViewOfFile(link);
        link = nullptr;
    }
    if (mapping) { CloseHandle(mapping); mapping=nullptr; }
    high=target=false;
    active=0;
}

SCSAPI_RESULT scs_input_init(scs_u32_t version, const scs_input_init_params_t* params) {
    if (version != SCS_INPUT_VERSION_1_00 || !params) return SCS_RESULT_unsupported;
    const auto* api = static_cast<const scs_input_init_params_v100_t*>(params);
    if (!api->common.game_id || strcmp(api->common.game_id,SCS_GAME_ID_EUT2)) return SCS_RESULT_unsupported;
    if (mapping) return SCS_RESULT_generic_error;
    wchar_t name[96];
    swprintf_s(name, L"Local\\RadioPilot_ETS2_radio_v2_%lu",GetCurrentProcessId());
    mapping = CreateFileMappingW(INVALID_HANDLE_VALUE,nullptr,PAGE_READWRITE,0,sizeof(Link),name);
    if (!mapping) return SCS_RESULT_generic_error;
    link = static_cast<Link*>(MapViewOfFile(mapping,FILE_MAP_WRITE,0,0,sizeof(Link)));
    if (!link) { scs_input_shutdown(); return SCS_RESULT_generic_error; }
    *link = {};
    scs_input_device_input_t button{};
    button.name="radiotoggle";
    button.display_name="ETS2 Radio";
    button.value_type=SCS_VALUE_TYPE_bool;
    scs_input_device_t device{};
    device.name="radiopilot";
    device.display_name="RadioPilot";
    device.type=SCS_INPUT_DEVICE_TYPE_semantical;
    device.input_count=1;
    device.inputs=&button;
    device.input_event_callback=poll;
    const auto status=api->register_device(&device);
    if (status!=SCS_RESULT_ok) scs_input_shutdown();
    else if (api->common.log) api->common.log(SCS_LOG_TYPE_message,"[RadioPilot] Source switch v2 ready");
    return status;
}
