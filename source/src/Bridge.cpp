#define WIN32_LEAN_AND_MEAN
#define DIRECTINPUT_VERSION 0x0800
#include <windows.h>
#include <appmodel.h>
#include <dinput.h>
#include <mmdeviceapi.h>
#include <audiopolicy.h>
#include <wrl/client.h>
#include <vector>
#include <algorithm>
#include <cwchar>
using Microsoft::WRL::ComPtr;
#define API extern "C" __declspec(dllexport)

// All controller operations are called on the window thread.
static ComPtr<IDirectInput8W> input;
static ComPtr<IDirectInputDevice8W> wheel;
static std::vector<DIDEVICEINSTANCEW> devices;
static BOOL CALLBACK collect(const DIDEVICEINSTANCEW* d, void*) {
    devices.push_back(*d);
    return DIENUM_CONTINUE;
}
API int Scan() {
    devices.clear();
    if (!input && FAILED(DirectInput8Create(GetModuleHandleW(nullptr), DIRECTINPUT_VERSION,
        IID_IDirectInput8W, reinterpret_cast<void**>(input.GetAddressOf()), nullptr))) return -1;
    if (FAILED(input->EnumDevices(DI8DEVCLASS_GAMECTRL, collect, nullptr, DIEDFL_ATTACHEDONLY))) return -1;
    return static_cast<int>(devices.size());
}
API void Info(int index, GUID* instance, GUID* product, wchar_t* name) {
    auto& d = devices.at(index);
    *instance = d.guidInstance;
    *product = d.guidProduct;
    wcscpy_s(name, MAX_PATH, d.tszInstanceName);
}
API void Disconnect() {
    if (wheel) wheel->Unacquire();
    wheel.Reset();
}
API int Connect(HWND window, const GUID* instance) {
    Disconnect();
    if (!input || FAILED(input->CreateDevice(*instance, &wheel, nullptr))) return 0;
    if (FAILED(wheel->SetDataFormat(&c_dfDIJoystick2)) ||
        FAILED(wheel->SetCooperativeLevel(window, DISCL_BACKGROUND | DISCL_NONEXCLUSIVE))) {
        Disconnect();
        return 0;
    }
    return 1;
}
API int ReadWheel(unsigned char* buttons, DWORD* hats) {
    if (!wheel) return 0;
    DIJOYSTATE2 state{};
    for (auto& pov : state.rgdwPOV) pov = 0xffffffff;
    if (FAILED(wheel->Poll())) {
        if (FAILED(wheel->Acquire()) || FAILED(wheel->Poll())) return 0;
    }
    if (FAILED(wheel->GetDeviceState(sizeof(state), &state))) return 0;
    memcpy(buttons, state.rgbButtons, sizeof(state.rgbButtons));
    memcpy(hats, state.rgdwPOV, sizeof(state.rgdwPOV));
    return 1;
}
static bool matches(DWORD pid, const wchar_t* file) {
    HANDLE p = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, FALSE, pid);
    if (!p) return false;
    wchar_t path[2048];
    DWORD length = ARRAYSIZE(path);
    BOOL ok = QueryFullProcessImageNameW(p, 0, path, &length);
    if (!ok) { CloseHandle(p); return false; }
    const auto slash = wcsrchr(path, L'\\');
    const wchar_t* image = slash ? slash+1 : path;
    bool match = _wcsicmp(image,file)==0;
    // The Store version can render audio in a helper shared by several
    // Apple products. Only accept that helper inside the Apple Music package.
    if (!match && _wcsicmp(file,L"AppleMusic.exe")==0 &&
        _wcsicmp(image,L"AMPLibraryAgent.exe")==0) {
        wchar_t family[256]{};
        UINT32 size=ARRAYSIZE(family);
        match = GetPackageFamilyName(p,&size,family)==ERROR_SUCCESS &&
            (_wcsicmp(family,L"AppleInc.AppleMusicWin_nzyj5cx40ttqa")==0 ||
             _wcsicmp(family,L"AppleInc.AppleMusic_nzyj5cx40ttqa")==0);
    }
    CloseHandle(p);
    return match;
}
API int GameActive() {
    DWORD pid = 0;
    GetWindowThreadProcessId(GetForegroundWindow(), &pid);
    return pid && matches(pid, L"eurotrucks2.exe");
}

// The mixer is always scoped to matching application sessions. Never touch
// endpoint volume, even when the selected player has not started yet.
static int mix(const wchar_t* file, int delta, int* muted) {
    ComPtr<IMMDeviceEnumerator> enumerator;
    ComPtr<IMMDeviceCollection> outputs;
    UINT count = 0;
    if (FAILED(CoCreateInstance(__uuidof(MMDeviceEnumerator), nullptr, CLSCTX_ALL,
        IID_PPV_ARGS(&enumerator))) ||
        FAILED(enumerator->EnumAudioEndpoints(eRender, DEVICE_STATE_ACTIVE, &outputs)) ||
        FAILED(outputs->GetCount(&count))) return -2;
    std::vector<ComPtr<ISimpleAudioVolume>> volumes;
    bool foundActive = false;
    float level = 0;
    BOOL mute = FALSE;
    for (UINT i=0; i<count; ++i) {
        ComPtr<IMMDevice> device;
        ComPtr<IAudioSessionManager2> manager;
        ComPtr<IAudioSessionEnumerator> sessions;
        int n = 0;
        if (FAILED(outputs->Item(i, &device)) ||
            FAILED(device->Activate(__uuidof(IAudioSessionManager2), CLSCTX_ALL,
                nullptr, reinterpret_cast<void**>(manager.GetAddressOf()))) ||
            FAILED(manager->GetSessionEnumerator(&sessions)) ||
            FAILED(sessions->GetCount(&n))) continue;
        for (int j=0; j<n; ++j) {
            ComPtr<IAudioSessionControl> control;
            ComPtr<IAudioSessionControl2> details;
            ComPtr<ISimpleAudioVolume> volume;
            DWORD pid = 0;
            AudioSessionState state;
            float v;
            BOOL m;
            if (FAILED(sessions->GetSession(j, &control)) ||
                FAILED(control->GetState(&state)) || state == AudioSessionStateExpired ||
                FAILED(control.As(&details)) || FAILED(details->GetProcessId(&pid)) ||
                !pid || !matches(pid, file) || FAILED(control.As(&volume)) ||
                FAILED(volume->GetMasterVolume(&v)) || FAILED(volume->GetMute(&m))) continue;
            if (volumes.empty() || (!foundActive && state == AudioSessionStateActive)) {
                foundActive = state == AudioSessionStateActive;
                level = v;
                mute = m;
            }
            volumes.push_back(volume);
        }
    }
    if (volumes.empty()) return -1;
    int percent = static_cast<int>(level * 100 + 0.5f);
    if (delta) {
        percent = std::clamp(percent + delta, 0, 100);
        for (auto& volume : volumes)
            if (FAILED(volume->SetMasterVolume(percent/100.f, nullptr))) return -2;
    }
    *muted = mute;
    return percent;
}
API int Mixer(const wchar_t* file, int delta, int* muted) {
    HRESULT hr = CoInitializeEx(nullptr, COINIT_MULTITHREADED);
    if (FAILED(hr) && hr != RPC_E_CHANGED_MODE) return -2;
    int value = mix(file, delta, muted);
    if (SUCCEEDED(hr)) CoUninitialize();
    return value;
}
