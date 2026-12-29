"""Unity WebExport.Run 빌드 결과를 itch.io용으로 패키징합니다."""
from pathlib import Path
import gzip
import zipfile

root = Path(__file__).resolve().parents[2]
build = root / "WebBeta"
page = (build / "index.html").read_text()
hook = 'document.querySelector("#unity-loading-bar").style.display = "none";'
if page.count(hook) != 1:
    raise RuntimeError("Unity 웹 템플릿의 실행 시점을 확인하세요.")
page = page.replace(hook, hook + "\n" + Path(__file__).with_name("look.js").read_text())
page = page.replace("</head>", """<style>
html,body{height:100%;margin:0;background:#090b10;overflow:hidden}
#unity-container{position:absolute!important;inset:0!important;transform:none!important;display:grid;place-items:center}
#unity-canvas{display:block;width:min(100vw,177.777778vh)!important;height:min(56.25vw,100vh)!important;outline:none}
#unity-footer{display:none}
</style></head>""")
page = page.replace("createUnityInstance(canvas, config,", "createUnityInstance(canvas, Object.assign(config,{devicePixelRatio:1}),")
data = build / "Build/WebBeta.data.gz"
out = root / "Golss-Boss-WebGL.zip"
with zipfile.ZipFile(out, "w") as archive:
    split = data.stat().st_size >= 199000000
    if split:
        size = count = 0
        with gzip.open(data, "rb") as stream:
            while chunk := stream.read(120000000):
                part = gzip.compress(chunk, compresslevel=6)
                assert gzip.decompress(part) == chunk
                archive.writestr(f"Build/part{count}.bin.gz", part)
                count += 1
                size += len(chunk)
        start = "script.onload = () => {"
        assert start in page
        page = page.replace(start, """script.onload = async () => {
          const bar=document.querySelector('#unity-progress-bar-full'), parts=[];
          try {
            for(let i=0;i<COUNT;i++){
              const r=await fetch(buildUrl+'/part'+i+'.bin.gz');
              if(!r.ok) throw new Error('HTTP '+r.status);
              parts.push(await r.blob());
              bar.style.width=(60*(i+1)/COUNT)+'%';
            }
            const data=new Blob(parts,{type:'application/octet-stream'});
            parts.length=0;
            if(data.size!==SIZE) throw new Error('데이터 크기가 다릅니다.');
            config.dataUrl=URL.createObjectURL(data);
          } catch(error) {
            document.querySelector('#unity-loading-bar').textContent='로딩 실패 · '+error.message;
            return;
          }
        """.replace("COUNT", str(count)).replace("SIZE", str(size)))
        page = page.replace("100 * progress +", "(60 + 40 * progress) +")
        page = page.replace(hook, "URL.revokeObjectURL(config.dataUrl);"+hook)
    for p in build.rglob("*"):
        if not p.is_file() or p.name.startswith(".") or p.name == "index.html" or "DoNotShip" in str(p):
            continue
        if p == data and split:
            continue
        archive.write(p, p.relative_to(build))
    archive.writestr("index.html", page)
with zipfile.ZipFile(out) as archive:
    sizes = [i.file_size for i in archive.infolist()]
    assert len(sizes)<1000 and sum(sizes)<500000000 and max(sizes)<200000000
    assert archive.testzip() is None
    print(out.name, len(sizes), sum(sizes), max(sizes))
