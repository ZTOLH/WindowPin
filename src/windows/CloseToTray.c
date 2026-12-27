#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <commctrl.h>

static const WCHAR owner_property[] = L"ZTOLH.WindowPin.CloseToTray.Owner.v2";
static const WCHAR attached_property[] = L"ZTOLH.WindowPin.CloseToTray.Attached.v2";
static const WCHAR pressed_property[] = L"ZTOLH.WindowPin.CloseToTray.Pressed.v2";
static const WCHAR receiver_property[] = L"ZTOLH.WindowPin.CloseToTray.Receiver.v2";
static const WCHAR control_name[] = L"ZTOLH.WindowPin.CloseToTray.Control.v2";
static const WCHAR notification_name[] = L"ZTOLH.WindowPin.CloseToTray.Park.v2";
static SRWLOCK lock = SRWLOCK_INIT;
static unsigned active_subclasses, active_calls;
static BOOL keep_until_exit;
static HMODULE held_module;

static LRESULT CALLBACK window_proc(HWND, UINT, WPARAM, LPARAM, UINT_PTR, DWORD_PTR);

static HWND receiver(HWND target)
{
    HWND owner = (HWND)GetPropW(target, owner_property);
    // Post the request without waiting. A busy controller is not permission to close.
    if (!owner || !GetPropW(owner, receiver_property)) return NULL;
    return owner;
}

static BOOL park(HWND target, HWND owner)
{
    UINT notification = RegisterWindowMessageW(notification_name);
    // The shell can send a batch of closes after the first one parked the group.
    if (!IsWindowVisible(target)) return TRUE;
    return notification && PostMessageW(owner, notification, (WPARAM)target, 0);
}

static BOOL hold_callback(void)
{
    BOOL ok;
    AcquireSRWLockExclusive(&lock);
    ok = held_module || GetModuleHandleExW(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS,
                                         (LPCWSTR)&window_proc, &held_module);
    if (ok) ++active_subclasses;
    ReleaseSRWLockExclusive(&lock);
    return ok;
}

static void drop_callback(void)
{
    AcquireSRWLockExclusive(&lock);
    if (--active_subclasses == 0 && active_calls) keep_until_exit = TRUE;
    ReleaseSRWLockExclusive(&lock);
}

static void detach(HWND target)
{
    RemovePropW(target, pressed_property);
    RemovePropW(target, attached_property);
    if (RemoveWindowSubclass(target, window_proc, 1)) drop_callback();
}

static LRESULT CALLBACK window_proc(HWND target, UINT msg, WPARAM wparam, LPARAM lparam,
                                    UINT_PTR id, DWORD_PTR ref)
{
    HWND owner;
    LRESULT result;
    UNREFERENCED_PARAMETER(id);
    AcquireSRWLockExclusive(&lock);
    ++active_calls;
    ReleaseSRWLockExclusive(&lock);
    if (msg == WM_NCDESTROY) {
        /* Never unload from within this callback. A later control message
           can release the retained reference, or process exit reclaims it. */
        detach(target);
        goto original;
    }
    if (msg == WM_CLOSE || msg == WM_SYSCOMMAND || msg == WM_NCLBUTTONDOWN || msg == WM_NCLBUTTONDBLCLK ||
        msg == WM_NCLBUTTONUP || msg == WM_LBUTTONUP) {
        owner = receiver(target);
        if (owner && owner == (HWND)ref) {
            if (msg == WM_CLOSE || (msg == WM_SYSCOMMAND && (wparam & 0xfff0) == SC_CLOSE)) {
                if (park(target, owner)) goto handled;
            } else if (msg == WM_NCLBUTTONDOWN || msg == WM_NCLBUTTONDBLCLK) {
                RemovePropW(target, pressed_property);
                if (wparam == HTCLOSE && SetPropW(target, pressed_property, owner)) goto handled;
            } else if (msg == WM_NCLBUTTONUP || msg == WM_LBUTTONUP) {
                HWND pressed = (HWND)RemovePropW(target, pressed_property);
                if (pressed == owner && msg == WM_NCLBUTTONUP && wparam == HTCLOSE && park(target, owner)) goto handled;
            }
        }
    }
original:
    result = DefSubclassProc(target, msg, wparam, lparam);
    goto done;
handled:
    result = 0;
done:
    AcquireSRWLockExclusive(&lock);
    --active_calls;
    ReleaseSRWLockExclusive(&lock);
    return result;
}

static LRESULT CALLBACK bootstrap(int code, WPARAM wparam, LPARAM lparam)
{
    if (code == HC_ACTION) {
        const CWPSTRUCT *m = (const CWPSTRUCT *)lparam;
        /* Registered control messages are above the normal system message range. */
        if (m->message >= 0xc000 && m->message == RegisterWindowMessageW(control_name)) {
            HWND target = m->hwnd, owner = (HWND)m->wParam;
            DWORD_PTR previous;
            HMODULE release = NULL;
            if (m->lParam == 1 && owner && owner == receiver(target)) {
                BOOL installed = GetWindowSubclass(target, window_proc, 1, &previous);
                if (installed || hold_callback()) {
                    if (SetWindowSubclass(target, window_proc, 1, (DWORD_PTR)owner)) {
                        if (!SetPropW(target, attached_property, owner)) detach(target);
                    } else if (!installed) drop_callback();
                }
            } else if (m->lParam == 0 && owner && owner == GetPropW(target, attached_property)) {
                detach(target);
            }
            /* The system holds the module while entering this hook. If the
               last subclass was removed from a nested callback, keep the
               extra reference until the target process exits. */
            AcquireSRWLockExclusive(&lock);
            if (!active_subclasses && !active_calls && held_module && !keep_until_exit) {
                release = held_module;
                held_module = NULL;
            }
            ReleaseSRWLockExclusive(&lock);
            if (release) FreeLibrary(release);
        }
    }
    return CallNextHookEx(NULL, code, wparam, lparam);
}

/* This is a per-UI-thread bootstrap, not a desktop-wide hook. The subclass
   sees the exact HWND, including synchronous shell close requests. */
HHOOK WINAPI InstallCloseToTrayV2(DWORD thread)
{
    HMODULE module = NULL;
    if (!thread || !GetModuleHandleExW(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS |
                                      GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT,
                                      (LPCWSTR)&bootstrap, &module)) return NULL;
    return SetWindowsHookExW(WH_CALLWNDPROC, bootstrap, module, thread);
}
