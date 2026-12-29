(() => {
    const canvas = document.getElementById("unity-canvas");
    const request = canvas.requestPointerLock?.bind(canvas);
    const button = document.createElement("button");
    button.type = "button";
    button.style.cssText = "position:fixed;bottom:10px;left:50%;transform:translateX(-50%);z-index:5;padding:6px 12px;border-radius:18px;background:#101822da;color:white;border:1px solid #ffffff66;cursor:pointer;white-space:nowrap;font:600 13px system-ui";
    document.body.append(button);
    const locked = () => document.pointerLockElement === canvas;
    let pending = false;
    let timer;
    let releasedAt = -Infinity;

    function render(message) {
        clearTimeout(timer);
        button.hidden = false;
        button.style.pointerEvents = locked() ? "none" : "auto";
        button.textContent = message || (locked() ? "시점 회전 중  ·  Esc 해제" : "마우스 고정  ·  L");
        if (locked()) timer = setTimeout(() => button.hidden = true, 1800);
    }

    function denied() {
        if (pending && !locked()) render("고정 실패  ·  L로 재시도");
        pending = false;
    }

    function lock() {
        if (pending || locked()) return;
        if (!request) return render("마우스 고정을 지원하는 브라우저가 필요합니다");
        canvas.focus({preventScroll: true});
        pending = true;
        try { request()?.catch(denied); }
        catch (error) { denied(); }
    }

    // Esc 직후에는 Unity가 마우스를 자동으로 다시 고정하지 않도록 한다.
    canvas.requestPointerLock = () => {
        if (performance.now() - releasedAt > 1200) lock();
    };
    document.addEventListener("pointerlockerror", denied);
    document.addEventListener("pointerlockchange", () => {
        pending = false;
        if (!locked()) releasedAt = performance.now();
        render();
    });
    button.onclick = lock;
    window.addEventListener("keydown", e => {
        if (e.code !== "KeyL" || e.repeat || e.altKey || e.ctrlKey || e.metaKey ||
            e.target.matches?.("input,textarea,[contenteditable=true]")) return;
        e.preventDefault();
        e.stopImmediatePropagation();
        if (locked()) document.exitPointerLock();
        else lock();
    }, true);
    window.addEventListener("blur", () => {
        if (locked()) document.exitPointerLock();
    });
    render();
})();
