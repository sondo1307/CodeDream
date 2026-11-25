#!/usr/bin/env python3
"""Cài và chạy toàn bộ repo CodeDream (QLĐT + web học code) trên một máy, cho từng thương hiệu.

Dùng (ở thư mục gốc repo; Windows dùng `py` hoặc `python` thay cho `python3`):
    python3 scripts/codedream.py kiem-tra                 # chỉ báo máy còn thiếu gì, không sửa gì
    python3 scripts/codedream.py cai                      # kiểm tra máy, tạo file cấu hình còn thiếu, bật PostgreSQL, build
    python3 scripts/codedream.py chay                     # cai, rồi bật API → web QLĐT → web học code → lớp học online (Ctrl+C để tắt cả)
    python3 scripts/codedream.py api | web | hoc | online # bật một server ở cửa sổ này (dùng cho .claude/launch.json)
Tuỳ chọn:
    --thuong-hieu codedream|deepcode   (mặc định codedream)
    --goi <file.tar.gz>                khôi phục gói do hoc-code/trien-khai/dong-goi-tu-mac.sh tạo (chỉ dùng ở lần đầu)
    --db-ngoai [--db-host H --db-port P --db-user U]
                                       dùng PostgreSQL có sẵn thay cho PostgreSQL trong compose.yaml (hỏi mật khẩu)
    --bo-qua-image                     không build image chấm bài Docker

File tạo ra (không nằm trong git, đã có thì giữ nguyên, chỉ báo chỗ sai và điền khoá tích hợp còn trống):
    .env                                            PG_PORT, PG_PASSWORD cho PostgreSQL của compose.yaml
    qldt/src/CodeDream.Api/.env | .env.deepcode     cấu hình API QLĐT (khoá JWT, mật khẩu admin ngẫu nhiên)
    hoc-code/src/CodeDream.HocCode/api-keys.json | api-keys.deepcode.json
    hoc-online/src/CodeDream.HocOnline/bi-mat.json | bi-mat.DeepCode.json   khoá tích hợp QLĐT, khoá LiveKit của lớp học online
    hoc-online/livekit/.env                         LIVEKIT_API_KEY, LIVEKIT_API_SECRET (bí mật ngẫu nhiên) cho LiveKit + egress
Lớp học online cần Docker (LiveKit + ghi hình: hoc-online/livekit/compose.yaml); không có Docker thì chay bỏ qua nó.
Giám sát AI của lớp online: mọi mô hình chạy trong trình duyệt học sinh (máy chủ không chạy mô hình nào, không còn sidecar).
cai tải thư viện + mô hình vào hoc-online/src/CodeDream.HocOnline/wwwroot/lib bằng Node (hoc-online/nhan-dien-web/tai-mo-hinh.mjs,
khoảng 60 MB đĩa); thiếu Node / lỗi thì chỉ cảnh báo, lớp online vẫn chạy (máy học sinh báo "Máy chủ thiếu mô hình AI").
Chỉ dùng thư viện chuẩn của Python. Chạy lại bao nhiêu lần cũng được.
"""
import argparse
import getpass
import json
import os
import re
import secrets
import shutil
import signal
import socket
import subprocess
import sys
import tarfile
import tempfile
import time
import urllib.error
import urllib.request
from datetime import datetime

GOC = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'))
HOC = os.path.join(GOC, 'hoc-code')
APP_HOC = os.path.join(HOC, 'src', 'CodeDream.HocCode')
QLDT = os.path.join(GOC, 'qldt')
API = os.path.join(QLDT, 'src', 'CodeDream.Api')
WEB = os.path.join(QLDT, 'src', 'CodeDream.Web')
SLN = os.path.join(GOC, 'CodeDream.slnx')
COMPOSE = os.path.join(GOC, 'compose.yaml')
ENV_GOC = os.path.join(GOC, '.env')
THU_MUC_LOG = os.path.join(GOC, 'log')
DOCKERFILE_CHAM = os.path.join(HOC, 'trien-khai', 'docker')
ONLINE = os.path.join(GOC, 'hoc-online')
APP_ONLINE = os.path.join(ONLINE, 'src', 'CodeDream.HocOnline')
COMPOSE_LIVEKIT = os.path.join(ONLINE, 'livekit', 'compose.yaml')
# LiveKit trên VPS (LIVEKIT_VPS trong hoc-online/livekit/.env): máy này chỉ chạy đường hầm SSH + egress.
COMPOSE_LIVEKIT_VPS = os.path.join(ONLINE, 'livekit', 'compose.vps.yaml')
THU_MUC_GHI_HINH = os.path.join(ONLINE, 'livekit', 'ghi-hinh')
ENV_LIVEKIT = os.path.join(ONLINE, 'livekit', '.env')
# Giám sát AI (hoc-online/docs/thiet-ke.md mục 41, 42, 48): mô hình chạy trong trình duyệt học sinh; script Node tải vào wwwroot/lib.
TAI_MO_HINH_WEB = os.path.join(ONLINE, 'nhan-dien-web', 'tai-mo-hinh.mjs')
LIB_ONLINE = os.path.join(APP_ONLINE, 'wwwroot', 'lib')
# File phải có trong wwwroot/lib để AI chạy trên trình duyệt (thiếu thì máy học sinh báo "thieu-thu-vien" / bỏ phân tích camera).
FILE_LIB_AI = (
    ('onnxruntime-web-1.31.1', ('ort.wasm.min.mjs', 'ort-wasm-simd-threaded.mjs', 'ort-wasm-simd-threaded.wasm')),
    ('mo-hinh-man-hinh-1', ('mobileclip-s0/vision_model_fp16.onnx', 'ocr/ch_PP-OCRv4_det_infer.onnx', 'ocr/ch_PP-OCRv4_rec_infer.onnx')),
    ('mediapipe-tasks-vision-1.2.2', ('vision_bundle.mjs', 'wasm/vision_wasm_internal.wasm', 'face_landmarker.task',
                                      'blaze_face_short_range.tflite')),
)
VOLUME_PG = 'codedream-pg'
PG_PORT_MAC_DINH = '5433'
WIN = os.name == 'nt'
MAC = sys.platform == 'darwin'

THUONG_HIEU = {
    'codedream': dict(ten='CodeDream', hoc=3100, api=8080, web=3000, online=3300, db='codedream_qldt', moi_truong='Development',
                      env='.env', mau='.env.example', sql='codedream_qldt.sql', file_cau_hinh_hoc='appsettings.json',
                      tham_so_hoc=[], moi_truong_online='Development', bi_mat_online='bi-mat.json'),
    'deepcode': dict(ten='DeepCode', hoc=4100, api=4080, web=4000, online=4300, db='deepcode_qldt', moi_truong='DeepCode',
                     env='.env.deepcode', mau='.env.deepcode.example', sql='deepcode_qldt.sql',
                     file_cau_hinh_hoc='appsettings.DeepCode.json', tham_so_hoc=['--environment', 'DeepCode'],
                     # Web lớp học online đọc bi-mat.json rồi bi-mat.<môi trường>.json (ghi đè): DeepCode có khoá riêng.
                     moi_truong_online='DeepCode', bi_mat_online='bi-mat.DeepCode.json'),
}


# ---------------------------------------------------------------- tiện ích in và file

def ok(s): print(f'  ✓ {s}')
def canh_bao(s): print(f'  ! {s}')
def loi(s): print(f'  ✗ {s}')
def buoc(s): print(f'\n== {s}')


def dung(s, ma=1):
    loi(s)
    sys.exit(ma)


def ghi_bi_mat(duong, noi_dung):
    """Ghi file chứa mật khẩu/khoá: chỉ chủ máy đọc được (trên macOS/Linux)."""
    os.makedirs(os.path.dirname(duong), exist_ok=True)
    with open(duong, 'w', encoding='utf-8', newline='\n') as f:
        f.write(noi_dung)
    if not WIN:
        os.chmod(duong, 0o600)


def doc_env(duong):
    kq = {}
    if not os.path.exists(duong):
        return kq
    with open(duong, encoding='utf-8-sig') as f:
        for dong in f:
            m = re.match(r'\s*([A-Za-z_][A-Za-z0-9_]*)\s*=(.*)$', dong)
            if m:
                v = m.group(2).strip()
                if len(v) >= 2 and v[0] == v[-1] and v[0] in '"\'':
                    v = v[1:-1]
                kq[m.group(1)] = v
    return kq


def dat_env(duong, gia_tri, noi_dung=None):
    """Đặt các biến trong file .env: sửa dòng đã có, chưa có thì thêm cuối file. Giữ nguyên mọi dòng khác."""
    if noi_dung is None:
        with open(duong, encoding='utf-8-sig') as f:
            noi_dung = f.read()
    dong_ra, con = [], dict(gia_tri)
    for dong in noi_dung.splitlines():
        m = re.match(r'\s*([A-Za-z_][A-Za-z0-9_]*)\s*=', dong)
        if m and m.group(1) in con:
            dong = f'{m.group(1)}={con.pop(m.group(1))}'
        dong_ra.append(dong)
    for k, v in con.items():
        dong_ra.append(f'{k}={v}')
    ghi_bi_mat(duong, '\n'.join(dong_ra) + '\n')


def doc_json(duong):
    """Đọc JSON, bỏ qua chú thích // (appsettings của ASP.NET cho phép)."""
    with open(duong, encoding='utf-8-sig') as f:
        van_ban = f.read()
    try:
        return json.loads(van_ban)
    except json.JSONDecodeError:
        return json.loads(re.sub(r'^\s*//.*$', '', van_ban, flags=re.M))


def cong_mo(cong, host='127.0.0.1'):
    with socket.socket() as s:
        s.settimeout(0.5)
        return s.connect_ex((host, int(cong))) == 0


def la_local(host):
    return (host or '').strip().lower() in ('localhost', '127.0.0.1', '::1')


def chay_lenh(lenh, **kw):
    """Chạy lệnh, bắt output. Không ném lỗi khi không tìm thấy chương trình."""
    try:
        return subprocess.run(lenh, capture_output=True, text=True, encoding='utf-8', errors='replace', **kw)
    except (OSError, subprocess.SubprocessError) as e:
        return subprocess.CompletedProcess(lenh, 127, '', str(e))


# ---------------------------------------------------------------- thương hiệu và đường dẫn

class ThuongHieu:
    def __init__(self, ma):
        self.ma = ma
        for k, v in THUONG_HIEU[ma].items():
            setattr(self, k, v)
        self.file_env = os.path.join(API, self.env)
        self.file_mau = os.path.join(API, self.mau)
        # Tên file api-keys và thư mục dữ liệu lấy theo appsettings của web học code (ô ThuongHieu).
        cau_hinh = {}
        for ten in ('appsettings.json', self.file_cau_hinh_hoc):
            try:
                cau_hinh.update(doc_json(os.path.join(APP_HOC, ten)).get('ThuongHieu') or {})
            except (OSError, ValueError):
                pass
        self.ten_api_keys = cau_hinh.get('FileApiKeys') or 'api-keys.json'
        self.ten_du_lieu = cau_hinh.get('ThuMucDuLieu') or 'du-lieu'
        self.file_api_keys = os.path.join(APP_HOC, self.ten_api_keys)
        self.thu_muc_du_lieu = os.path.join(APP_HOC, self.ten_du_lieu)
        self.url_api = f'http://localhost:{self.api}'
        self.url_web = f'http://localhost:{self.web}'
        self.url_hoc = f'http://localhost:{self.hoc}'
        self.url_online = f'http://localhost:{self.online}'
        self.file_bi_mat_online = os.path.join(APP_ONLINE, self.bi_mat_online)


# ---------------------------------------------------------------- kiểm tra phần mềm trên máy

def tim_dotnet():
    dn = shutil.which('dotnet')
    if dn:
        return dn
    # Vừa cài xong nhưng cửa sổ chưa nhận PATH mới, hoặc cài bằng dotnet-install.sh vào ~/.dotnet.
    cho = ([os.path.join(os.environ.get('ProgramFiles', r'C:\Program Files'), 'dotnet', 'dotnet.exe'),
            os.path.expanduser(r'~\.dotnet\dotnet.exe')] if WIN else
           [os.path.expanduser('~/.dotnet/dotnet'), '/usr/local/share/dotnet/dotnet', '/usr/share/dotnet/dotnet',
            '/usr/lib/dotnet/dotnet', '/opt/homebrew/bin/dotnet', '/usr/local/bin/dotnet'])
    for p in cho:
        if os.path.isfile(p):
            # Server con (apphost) tìm runtime theo DOTNET_ROOT khi dotnet không nằm trong PATH.
            os.environ.setdefault('DOTNET_ROOT', os.path.dirname(os.path.realpath(p)))
            return p
    return None


def huong_dan_cai(phan_mem):
    if phan_mem == 'dotnet':
        if MAC: return 'brew install --cask dotnet-sdk   (hoặc tải ở https://dotnet.microsoft.com/download/dotnet/10.0)'
        if WIN: return 'winget install Microsoft.DotNet.SDK.10'
        return 'curl -fsSL https://dot.net/v1/dotnet-install.sh | bash -s -- --channel 10.0   (rồi thêm ~/.dotnet vào PATH)'
    if MAC: return 'brew install --cask docker   (rồi mở ứng dụng Docker một lần)'
    if WIN: return 'winget install Docker.DockerDesktop   (rồi mở Docker Desktop một lần)'
    return 'sudo apt-get install -y docker.io docker-compose-v2 && sudo usermod -aG docker "$USER"   (đăng xuất rồi đăng nhập lại)'


def kiem_tra_dotnet():
    dn = tim_dotnet()
    if not dn:
        loi(f'Không thấy lệnh dotnet. Cài .NET 10 SDK: {huong_dan_cai("dotnet")}')
        return None
    sdk = chay_lenh([dn, '--list-sdks']).stdout
    ban = re.findall(r'^(10\.\S+)', sdk, re.M)
    if not ban:
        loi(f'Chưa có .NET 10 SDK (dotnet --list-sdks không có bản 10.x). Cài: {huong_dan_cai("dotnet")}')
        return None
    ok(f'.NET SDK {ban[-1]}')
    return dn


def tim_docker():
    d = shutil.which('docker')
    if not d:
        for p in ([r'C:\Program Files\Docker\Docker\resources\bin\docker.exe'] if WIN else
                  ['/usr/local/bin/docker', '/opt/homebrew/bin/docker', os.path.expanduser('~/.docker/bin/docker'),
                   '/Applications/Docker.app/Contents/Resources/bin/docker']):
            if os.path.exists(p):
                return p
    return d


def trang_thai_docker(docker):
    """'thieu' | 'tat' | 'quyen' | 'chay'"""
    if not docker:
        return 'thieu'
    r = chay_lenh([docker, 'info', '--format', '{{.ServerVersion}}'], timeout=20)
    if r.returncode == 0:
        return 'chay'
    if 'permission denied' in (r.stderr or '').lower():
        return 'quyen'
    return 'tat'


def bat_docker(docker):
    """Mở Docker Desktop (macOS/Windows) rồi chờ tối đa 3 phút."""
    if MAC:
        chay_lenh(['open', '-a', 'Docker'])
    elif WIN:
        exe = r'C:\Program Files\Docker\Docker\Docker Desktop.exe'
        if os.path.exists(exe):
            subprocess.Popen([exe], creationflags=getattr(subprocess, 'DETACHED_PROCESS', 0))
        else:
            return False
    else:
        return False
    print('    Đang mở Docker Desktop, chờ tối đa 3 phút ...')
    for _ in range(60):
        time.sleep(3)
        if trang_thai_docker(docker) == 'chay':
            return True
    return False


def lenh_compose(docker):
    if docker and chay_lenh([docker, 'compose', 'version']).returncode == 0:
        return [docker, 'compose', '--project-directory', GOC, '-f', COMPOSE]
    dc = shutil.which('docker-compose')
    if dc:
        return [dc, '--project-directory', GOC, '-f', COMPOSE]
    return None


def image_cham():
    try:
        return doc_json(os.path.join(APP_HOC, 'appsettings.json'))['ChayCode']['ImageDocker']
    except (OSError, ValueError, KeyError, TypeError):
        return 'codedream-cham:1'


def livekit_o_vps():
    """LiveKit chạy trên VPS (đặt LIVEKIT_VPS trong hoc-online/livekit/.env) thay vì tại máy này."""
    return bool(doc_env(ENV_LIVEKIT).get('LIVEKIT_VPS')) if os.path.exists(ENV_LIVEKIT) else False


def lenh_compose_livekit(docker):
    """docker compose của LiveKit cho lớp học online: tại chỗ (redis + livekit + egress) hoặc chế độ VPS (đường hầm SSH + egress)."""
    tham_so = ['-p', 'hoc-online-vps', '-f', COMPOSE_LIVEKIT_VPS] if livekit_o_vps() else ['-f', COMPOSE_LIVEKIT]
    if docker and chay_lenh([docker, 'compose', 'version']).returncode == 0:
        return [docker, 'compose'] + tham_so
    dc = shutil.which('docker-compose')
    return [dc] + tham_so if dc else None


def bat_livekit(docker):
    """Bật LiveKit + egress (ghi hình) bằng docker compose. Trả về False nếu không bật được."""
    compose = lenh_compose_livekit(docker)
    if not compose:
        canh_bao('Không có docker compose nên không bật được LiveKit (lớp học online).')
        return False
    os.makedirs(THU_MUC_GHI_HINH, exist_ok=True)
    if not WIN and not MAC:
        # Linux: egress chạy bằng người dùng khác (uid 1001) nên cần quyền ghi vào thư mục ghi hình.
        try:
            os.chmod(THU_MUC_GHI_HINH, 0o777)
        except OSError:
            pass
    khoa, bi_mat = khoa_livekit()
    dong_bo_khoa_livekit(khoa, bi_mat)
    env = dict(os.environ)
    env.setdefault('LIVEKIT_NODE_IP', '127.0.0.1')
    # Khoá lấy từ hoc-online/livekit/.env (compose cũng tự đọc file này); ghi rõ để biến cũ trong shell không ghi đè.
    env['LIVEKIT_API_KEY'], env['LIVEKIT_API_SECRET'] = khoa, bi_mat
    chinh = 'duong-ham' if livekit_o_vps() else 'livekit'
    dang_chay = chay_lenh(compose + ['ps', '--status', 'running', '-q', chinh], env=env).stdout.strip() and \
        chay_lenh(compose + ['ps', '--status', 'running', '-q', 'egress'], env=env).stdout.strip()
    # Đang chạy vẫn gọi up -d: compose chỉ tạo lại container khi cấu hình đổi (vd. lần đầu chuyển từ khoá thử sang khoá riêng).
    print('    ' + ('Kiểm tra cấu hình LiveKit + ghi hình đang chạy' if dang_chay
                    else 'Bật LiveKit + ghi hình bằng docker compose (lần đầu tải image khoảng 1 GB)') + ' ...')
    if subprocess.run(compose + ['up', '-d'] + (['--build'] if livekit_o_vps() else []), env=env).returncode != 0:
        canh_bao('Không bật được LiveKit (xem lỗi phía trên; cổng 7880, 7881, 7882/udp có bị chương trình khác giữ không?).')
        return False
    for _ in range(30):
        if cong_mo(7880):
            ok('LiveKit trên VPS đã nối qua đường hầm SSH (ws://localhost:7880).' if livekit_o_vps() else
               f'LiveKit đã chạy (ws://localhost:7880, LIVEKIT_NODE_IP={env["LIVEKIT_NODE_IP"]}).')
            return True
        time.sleep(1)
    canh_bao('LiveKit chưa mở cổng 7880 sau 30 giây: xem docker compose -f hoc-online/livekit/compose.yaml logs livekit')
    return False


# ---------------------------------------------------------------- file cấu hình

def cau_hinh_goc(docker, chi_doc=False):
    """File .env ở gốc repo: PG_PORT, PG_PASSWORD cho compose.yaml."""
    if os.path.exists(ENV_GOC):
        g = doc_env(ENV_GOC)
        if not chi_doc:
            thieu = {}
            if not g.get('PG_PORT'): thieu['PG_PORT'] = PG_PORT_MAC_DINH
            if not g.get('PG_PASSWORD'): thieu['PG_PASSWORD'] = secrets.token_urlsafe(24)
            if thieu:
                dat_env(ENV_GOC, thieu)
                ok(f'Đã thêm {", ".join(thieu)} vào {ENV_GOC}.')
                g.update(thieu)
            else:
                ok(f'Đã có {ENV_GOC} (PostgreSQL của compose cổng {g["PG_PORT"]}).')
        g.setdefault('PG_PORT', PG_PORT_MAC_DINH)
        return g
    if chi_doc:
        return {'PG_PORT': PG_PORT_MAC_DINH}
    g = {'PG_PORT': PG_PORT_MAC_DINH, 'PG_PASSWORD': secrets.token_urlsafe(24)}
    ghi_bi_mat(ENV_GOC, '# Tự sinh bởi scripts/codedream.py: PostgreSQL trong compose.yaml. Không đưa lên git.\n'
                        '# PG_PASSWORD chỉ có tác dụng lúc tạo volume codedream-pg lần đầu; đổi sau đó không đổi được mật khẩu cũ.\n'
                        f'PG_PORT={g["PG_PORT"]}\nPG_PASSWORD={g["PG_PASSWORD"]}\n')
    ok(f'Đã tạo {ENV_GOC} (mật khẩu PostgreSQL ngẫu nhiên, cổng {g["PG_PORT"]}).')
    if docker and trang_thai_docker(docker) == 'chay' and \
            chay_lenh([docker, 'volume', 'inspect', VOLUME_PG]).returncode == 0:
        canh_bao(f'Volume Docker {VOLUME_PG} đã có từ trước nên vẫn giữ mật khẩu cũ: điền mật khẩu cũ vào PG_PASSWORD '
                 f'trong {ENV_GOC} và DB_PASSWORD của QLĐT, hoặc xoá volume (MẤT DỮ LIỆU): docker volume rm {VOLUME_PG}')
    return g


def doc_khoa_hoc(th):
    try:
        return (doc_json(th.file_api_keys).get('Qldt') or {}).get('KhoaTichHop') or ''
    except (OSError, ValueError, AttributeError):
        return ''


def tao_env_api(th, a, goc):
    """Tạo file cấu hình API QLĐT của thương hiệu từ mẫu, nếu chưa có. Trả về (giá trị, mới tạo?)."""
    if os.path.exists(th.file_env):
        ok(f'Đã có {th.file_env}, giữ nguyên.')
        return doc_env(th.file_env), False
    if not os.path.exists(th.file_mau):
        dung(f'Không thấy file mẫu {th.file_mau}.')
    gia_tri = {
        'APP_PORT': str(th.api),
        'DB_NAME': th.db,
        'HOC_CODE_URL': th.url_hoc,
        'JWT_SECRET': secrets.token_urlsafe(48),
        'ADMIN_PASSWORD': secrets.token_urlsafe(9),
        'TICH_HOP_HOC_CODE_KEY': doc_khoa_hoc(th) or secrets.token_urlsafe(32),
    }
    gia_tri.update(gia_tri_db(a, goc))
    with open(th.file_mau, encoding='utf-8-sig') as f:
        mau = f.read()
    cors = doc_env(th.file_mau).get('CORS_ORIGINS', '')
    gia_tri['CORS_ORIGINS'] = them_nguon(cors, th.url_web)
    dat_env(th.file_env, gia_tri, mau)
    ok(f'Đã tạo {th.file_env} (khoá JWT, khoá tích hợp và mật khẩu admin ngẫu nhiên).')
    e = doc_env(th.file_env)
    print(f'    Đăng nhập QLĐT lần đầu: tài khoản {e.get("ADMIN_PHONE", "admin")}, mật khẩu {e["ADMIN_PASSWORD"]}'
          f'  (lưu lại; mật khẩu cũng nằm ở ADMIN_PASSWORD trong file trên)')
    return e, True


def them_nguon(cors, nguon):
    cors = (cors or '').strip()
    if cors == '*' or nguon in [c.strip() for c in cors.split(',')]:
        return cors
    return f'{cors},{nguon}' if cors else nguon


def gia_tri_db(a, goc):
    """DB_* cho file cấu hình mới (hoặc gói khôi phục): PostgreSQL của compose, hoặc PostgreSQL có sẵn (--db-ngoai)."""
    if a.db_ngoai:
        if not hasattr(a, '_mat_khau_db'):
            a._mat_khau_db = getpass.getpass(f'   Mật khẩu PostgreSQL ({a.db_user}@{a.db_host}:{a.db_port}): ')
        return {'DB_HOST': a.db_host, 'DB_PORT': str(a.db_port), 'DB_USER': a.db_user, 'DB_PASSWORD': a._mat_khau_db}
    return {'DB_HOST': 'localhost', 'DB_PORT': goc['PG_PORT'], 'DB_USER': 'postgres', 'DB_PASSWORD': goc['PG_PASSWORD']}


def kiem_tra_env(th, e, goc):
    """Báo chỗ lệch so với thương hiệu. Trả về False nếu có lỗi chắc chắn làm API không chạy."""
    tot = True
    for k, v in (('APP_PORT', str(th.api)), ('DB_NAME', th.db), ('HOC_CODE_URL', th.url_hoc)):
        if e.get(k, '') != v:
            canh_bao(f'{th.env}: {k}={e.get(k) or "(trống)"}; {th.ten} cần {k}={v}.')
    cors = e.get('CORS_ORIGINS', '*') or '*'
    if cors != '*' and th.url_web not in [c.strip() for c in cors.split(',')]:
        canh_bao(f'{th.env}: CORS_ORIGINS chưa có {th.url_web} → web QLĐT không gọi được API. Thêm vào (cách nhau dấu phẩy).')
    cho_trong = [k for k, v in e.items() if re.fullmatch(r'<.*>', v)]
    if cho_trong:
        loi(f'{th.env}: còn ô chưa điền {", ".join(cho_trong)} (giá trị dạng <...>). Điền vào, hoặc xoá file để script tạo lại.')
        tot = False
    if len(e.get('JWT_SECRET', '')) < 32:
        canh_bao(f'{th.env}: JWT_SECRET ngắn hơn 32 ký tự.')
    if la_local(e.get('DB_HOST', 'localhost')) and e.get('DB_PORT') == goc.get('PG_PORT') and goc.get('PG_PASSWORD') \
            and e.get('DB_PASSWORD') != goc['PG_PASSWORD']:
        canh_bao(f'{th.env}: DB_PASSWORD khác PG_PASSWORD trong {ENV_GOC} (PostgreSQL của compose) → API sẽ không đăng nhập được CSDL.')
    return tot


def mac_dinh_api_keys():
    """Nội dung mặc định giống ApiKeyFile mặc định (hoc-code/src/CodeDream.HocCode/AI/ApiKeyFile.cs)."""
    model = {'claude': ('claude-haiku-5-5', 'claude-haiku-5-5', 'claude-sonnet-5-5'),
             'gemini': ('gemini-3.1-flash-lite', 'gemini-3.8-flash', 'gemini-3.8-flash')}
    try:
        with open(os.path.join(APP_HOC, 'AI', 'ApiKeyFile.cs'), encoding='utf-8-sig') as f:
            cs = f.read()
        for ma, nhan in (('claude', r'"claude"'), ('gemini', r'_')):
            m = re.search(nhan + r'\s*=>\s*new\(\)\s*\{\s*ModelRe\s*=\s*"([^"]*)",\s*ModelVua\s*=\s*"([^"]*)",\s*ModelManh\s*=\s*"([^"]*)"', cs)
            if m:
                model[ma] = m.groups()
    except OSError:
        pass
    def ben(ma):
        re_, vua, manh = model[ma]
        return {'ApiKey': '', 'ModelRe': re_, 'ModelVua': vua, 'ModelManh': manh}
    return {'Gemini': ben('gemini'), 'Claude': ben('claude'), 'Qldt': {'KhoaTichHop': ''},
            'TuyenSinh': {'KhoaTichHop': '', 'ChoChamKhongCachLy': False}}


def ghi_api_keys(th, k):
    ghi_bi_mat(th.file_api_keys, json.dumps(k, ensure_ascii=False, indent=2) + '\n')


def dong_bo_khoa(th):
    """Khoá tích hợp QLĐT ↔ web học code: điền chỗ còn trống, lệch thì chỉ báo."""
    if os.path.exists(th.file_api_keys):
        try:
            k = doc_json(th.file_api_keys)
        except ValueError:
            loi(f'{th.file_api_keys} không phải JSON hợp lệ: sửa tay rồi chạy lại.')
            return False
        ok(f'Đã có {th.file_api_keys}.')
    else:
        k = mac_dinh_api_keys()
        ghi_api_keys(th, k)
        ok(f'Đã tạo {th.file_api_keys} (ô API key AI để trống).')
    e = doc_env(th.file_env)
    khoa_qldt = e.get('TICH_HOP_HOC_CODE_KEY', '')
    if re.fullmatch(r'<.*>', khoa_qldt):
        khoa_qldt = ''
    khoa_hoc = (k.get('Qldt') or {}).get('KhoaTichHop', '')
    if khoa_qldt and khoa_hoc:
        if khoa_qldt == khoa_hoc:
            ok('Khoá tích hợp QLĐT ↔ web học code đã khớp.')
        else:
            loi(f'Khoá tích hợp lệch: TICH_HOP_HOC_CODE_KEY trong {th.env} khác Qldt.KhoaTichHop trong {th.ten_api_keys}. '
                'Chép một giá trị sang chỗ kia (script không tự ghi đè).')
            return False
    elif khoa_qldt or khoa_hoc:
        khoa = khoa_qldt or khoa_hoc
        if not khoa_hoc:
            k.setdefault('Qldt', {})['KhoaTichHop'] = khoa
            ghi_api_keys(th, k)
            ok(f'Đã điền Qldt.KhoaTichHop trong {th.ten_api_keys} theo QLĐT.')
        else:
            dat_env(th.file_env, {'TICH_HOP_HOC_CODE_KEY': khoa})
            ok(f'Đã điền TICH_HOP_HOC_CODE_KEY trong {th.env} theo web học code.')
    else:
        khoa = secrets.token_urlsafe(32)
        k.setdefault('Qldt', {})['KhoaTichHop'] = khoa
        ghi_api_keys(th, k)
        dat_env(th.file_env, {'TICH_HOP_HOC_CODE_KEY': khoa})
        ok('Đã tạo khoá tích hợp ngẫu nhiên, ghi vào cả hai file.')
    if not co_key_ai(k):
        canh_bao(f'Chưa có API key AI trong {th.ten_api_keys}: Robo chạy chế độ thử (mock). '
                 'Dán key Gemini hoặc Claude vào ô ApiKey rồi khởi động lại web học code.')
    return True


def co_key_ai(k):
    return any(((k.get(b) or {}).get('ApiKey') or '').strip() for b in ('Gemini', 'Claude'))


def khoa_livekit():
    """(khoá, bí mật) LiveKit trong hoc-online/livekit/.env; chưa có hoặc bí mật ngắn hơn 32 ký tự thì sinh mới."""
    g = doc_env(ENV_LIVEKIT)
    khoa, bi_mat = g.get('LIVEKIT_API_KEY', ''), g.get('LIVEKIT_API_SECRET', '')
    ten = os.path.relpath(ENV_LIVEKIT, GOC)
    if khoa and len(bi_mat) >= 32:
        return khoa, bi_mat
    khoa = khoa or 'hoc-online'
    bi_mat = secrets.token_hex(24)  # 48 ký tự hex: không có ký tự đặc biệt với YAML ("khoá: bí mật") hay .env
    dat_env(ENV_LIVEKIT, {'LIVEKIT_API_KEY': khoa, 'LIVEKIT_API_SECRET': bi_mat},
            None if os.path.exists(ENV_LIVEKIT) else
            '# Tự sinh bởi scripts/codedream.py: khoá API của LiveKit + egress (hoc-online/livekit/compose.yaml). Không đưa lên git.\n'
            '# Web lớp học online dùng cùng khoá (LiveKit:ApiKey/ApiSecret trong bi-mat*.json). Đổi khoá thì chạy lại script.')
    ok(f'Đã tạo khoá LiveKit ngẫu nhiên trong {ten}.')
    return khoa, bi_mat


def dong_bo_khoa_livekit(khoa, bi_mat):
    """Chép khoá LiveKit vào bi-mat*.json của web lớp học online (để chạy tay / Development dùng đúng khoá).
    Ô trống hoặc còn khoá thử (secret) thì ghi; đã có khoá riêng khác thì chỉ báo (có thể đang dùng LiveKit khác)."""
    files = [os.path.join(APP_ONLINE, 'bi-mat.json')]
    for t in THUONG_HIEU.values():
        f = os.path.join(APP_ONLINE, t['bi_mat_online'])
        if f not in files and os.path.exists(f):
            files.append(f)
    for f in files:
        ten = os.path.relpath(f, GOC)
        k = {}
        if os.path.exists(f):
            try:
                k = doc_json(f)
            except ValueError:
                loi(f'{ten} không phải JSON hợp lệ: sửa tay rồi chạy lại.')
                continue
            if not isinstance(k, dict):
                loi(f'{ten} phải là một đối tượng JSON.')
                continue
        lk = k.get('LiveKit') if isinstance(k.get('LiveKit'), dict) else {}
        co_khoa, co_bi_mat = lk.get('ApiKey') or '', lk.get('ApiSecret') or ''
        if (co_khoa, co_bi_mat) == (khoa, bi_mat):
            continue
        if co_bi_mat and co_bi_mat != 'secret' and len(co_bi_mat) >= 32:
            canh_bao(f'{ten}: LiveKit.ApiKey/ApiSecret khác khoá trong {os.path.relpath(ENV_LIVEKIT, GOC)} (script không tự ghi đè). '
                     'Chạy bằng script thì khoá của script được dùng; chạy tay thì sửa cho giống.')
            continue
        lk['ApiKey'], lk['ApiSecret'] = khoa, bi_mat
        k['LiveKit'] = lk
        ghi_bi_mat(f, json.dumps(k, ensure_ascii=False, indent=2) + '\n')
        ok(f'Đã ghi khoá LiveKit vào {ten}.')


def khoa_qldt(th):
    """TICH_HOP_HOC_CODE_KEY trong cấu hình API QLĐT của thương hiệu ('' nếu chưa có)."""
    khoa = doc_env(th.file_env).get('TICH_HOP_HOC_CODE_KEY', '')
    return '' if re.fullmatch(r'<.*>', khoa) else khoa


def dong_bo_khoa_online(th):
    """Khoá tích hợp QLĐT cho lớp học online (bi-mat*.json): tạo / điền chỗ trống theo QLĐT, lệch thì chỉ báo.
    Khi chạy bằng script này khoá còn được truyền qua biến môi trường Qldt__KhoaTichHop, file là để chạy tay."""
    khoa = khoa_qldt(th)
    ten = os.path.relpath(th.file_bi_mat_online, GOC)
    k = {}
    if os.path.exists(th.file_bi_mat_online):
        try:
            k = doc_json(th.file_bi_mat_online)
        except ValueError:
            loi(f'{ten} không phải JSON hợp lệ: sửa tay rồi chạy lại.')
            return False
        if not isinstance(k, dict):
            loi(f'{ten} phải là một đối tượng JSON.')
            return False
    co = ((k.get('Qldt') or {}).get('KhoaTichHop') or '') if isinstance(k.get('Qldt'), dict) else ''
    if co and khoa and co != khoa:
        loi(f'Khoá tích hợp lệch: Qldt.KhoaTichHop trong {ten} khác TICH_HOP_HOC_CODE_KEY trong {th.env}. '
            'Chép giá trị của QLĐT sang (script không tự ghi đè).')
        return False
    if co:
        ok(f'{ten}: khoá tích hợp QLĐT đã có' + (' và khớp.' if khoa else '.'))
        return True
    if not khoa:
        canh_bao(f'Chưa có TICH_HOP_HOC_CODE_KEY trong {th.env} nên chưa điền được {ten}.')
        return True
    if not isinstance(k.get('Qldt'), dict):
        k['Qldt'] = {}
    k['Qldt']['KhoaTichHop'] = khoa
    ghi_bi_mat(th.file_bi_mat_online, json.dumps(k, ensure_ascii=False, indent=2) + '\n')
    ok(f'Đã ghi khoá tích hợp QLĐT vào {ten}.')
    return True


# ---------------------------------------------------------------- khôi phục gói từ máy cũ

def giai_nen_goi(duong):
    if not os.path.isfile(duong):
        dung(f'Không thấy file gói {duong}.')
    tam = tempfile.mkdtemp(prefix='codedream-goi-')
    with tarfile.open(duong, 'r:*') as t:
        goc_tam = os.path.realpath(tam)
        for m in t.getmembers():
            dich = os.path.realpath(os.path.join(tam, m.name))
            if not (dich == goc_tam or dich.startswith(goc_tam + os.sep)) or m.issym() or m.islnk() or m.isdev():
                shutil.rmtree(tam, ignore_errors=True)
                dung(f'Gói {duong} có mục không an toàn ({m.name}), dừng lại.')
        if sys.version_info >= (3, 12):
            t.extractall(tam, filter='data')
        else:
            t.extractall(tam)
    goi = os.path.join(tam, 'goi')
    if not os.path.isdir(goi):
        shutil.rmtree(tam, ignore_errors=True)
        dung('Gói không đúng định dạng (thiếu thư mục goi/). Tạo bằng hoc-code/trien-khai/dong-goi-tu-mac.sh.')
    return tam, goi


def sao_luu_cu(duong):
    if os.path.lexists(duong):
        cu = f'{duong}.truoc-goi-{datetime.now():%Y%m%d-%H%M%S}'
        os.replace(duong, cu)
        canh_bao(f'Đã có {os.path.basename(duong)}: đổi tên thành {os.path.basename(cu)} rồi dùng bản trong gói.')


def khoi_phuc_file(th, goi, a, goc):
    """Chép file cấu hình và dữ liệu của thương hiệu từ gói. Trả về đường dẫn file .sql (hoặc None)."""
    print(f'    Khôi phục gói {os.path.basename(a.goi)} (thương hiệu {th.ten}):')
    co = False
    nguon = os.path.join(goi, 'hoc-code', th.ten_api_keys)
    if os.path.isfile(nguon):
        sao_luu_cu(th.file_api_keys)
        shutil.copyfile(nguon, th.file_api_keys)
        if not WIN: os.chmod(th.file_api_keys, 0o600)
        ok(f'{th.ten_api_keys} (API key AI, khoá tích hợp)'); co = True
    nguon = os.path.join(goi, 'hoc-code', th.ten_du_lieu)
    if os.path.isdir(nguon):
        sao_luu_cu(th.thu_muc_du_lieu)
        shutil.copytree(nguon, th.thu_muc_du_lieu)
        ok(f'{th.ten_du_lieu}/ (bài nộp, hỏi đáp)'); co = True
    nguon = os.path.join(goi, 'qldt', th.env)
    if os.path.isfile(nguon):
        sao_luu_cu(th.file_env)
        shutil.copyfile(nguon, th.file_env)
        with open(th.file_env, encoding='utf-8-sig') as f:
            noi_dung = f.read()
        # Máy mới dùng PostgreSQL của compose (hoặc --db-ngoai), không dùng địa chỉ/mật khẩu CSDL của máy cũ.
        moi = gia_tri_db(a, goc)
        moi['CORS_ORIGINS'] = them_nguon(doc_env(th.file_env).get('CORS_ORIGINS', ''), th.url_web)
        dat_env(th.file_env, moi, noi_dung)
        ok(f'{th.env} (DB_HOST/DB_PORT/DB_USER/DB_PASSWORD đổi theo máy này)'); co = True
    sql = os.path.join(goi, 'qldt', th.sql)
    if not os.path.isfile(sql):
        sql = None
    if not co and not sql:
        canh_bao(f'Gói không có dữ liệu của {th.ten}.')
    for ma, khac in THUONG_HIEU.items():
        if ma != th.ma and os.path.isfile(os.path.join(goi, 'qldt', khac['env'])):
            print(f'    Gói còn có dữ liệu {khac["ten"]}: chạy thêm lệnh này với --thuong-hieu {ma} --goi <file>.')
    return sql


def psql_compose(compose, user, db, sql_lenh=None, stdin=None):
    lenh = compose + ['exec', '-T', 'postgres', 'psql', '-q', '-U', user, '-d', db]
    lenh += ['-tAc', sql_lenh] if sql_lenh else ['-v', 'ON_ERROR_STOP=0']
    if stdin is not None:
        with open(stdin, 'rb') as f:
            r = subprocess.run(lenh, stdin=f, capture_output=True)
        return subprocess.CompletedProcess(lenh, r.returncode, r.stdout.decode('utf-8', 'replace'), r.stderr.decode('utf-8', 'replace'))
    return chay_lenh(lenh)


def nap_csdl(th, sql, compose_dung):
    """Nạp bản sao lưu vào CSDL của thương hiệu, chỉ khi CSDL chưa có bảng nào (không ghi đè dữ liệu)."""
    e = doc_env(th.file_env)
    db, user = e.get('DB_NAME', th.db), e.get('DB_USER', 'postgres')
    if not re.fullmatch(r'[A-Za-z0-9_]+', db) or not re.fullmatch(r'[A-Za-z0-9_]+', user):
        loi(f'Tên CSDL/người dùng lạ ({db}/{user}), bỏ qua nạp dữ liệu.'); return
    print(f'    Nạp bản sao lưu vào {db} ...')
    if compose_dung:
        co_db = psql_compose(compose_dung, user, 'postgres', f"SELECT 1 FROM pg_database WHERE datname='{db}'")
        if co_db.returncode != 0:
            loi(f'Không truy vấn được PostgreSQL: {co_db.stderr.strip()[:300]}'); return
        if co_db.stdout.strip() == '1':
            so_bang = psql_compose(compose_dung, user, db,
                                   "SELECT count(*) FROM information_schema.tables WHERE table_schema='public'").stdout.strip()
            if so_bang not in ('', '0'):
                canh_bao(f'CSDL {db} đã có {so_bang} bảng: KHÔNG ghi đè. Muốn nạp lại thì xoá CSDL trước: '
                         f'docker compose exec postgres dropdb -U {user} {db}'); return
        else:
            r = psql_compose(compose_dung, user, 'postgres', f'CREATE DATABASE "{db}"')
            if r.returncode != 0:
                loi(f'Không tạo được CSDL {db}: {r.stderr.strip()[:300]}'); return
        r = psql_compose(compose_dung, user, db, stdin=sql)
    else:
        psql = shutil.which('psql')
        if not psql:
            canh_bao(f'Cần lệnh psql để nạp {os.path.basename(sql)} vào PostgreSQL có sẵn. Cài psql rồi chạy tay: '
                     f'psql -h {e.get("DB_HOST")} -p {e.get("DB_PORT")} -U {user} -d {db} -f <file .sql trong gói>'); return
        moi_truong = dict(os.environ, PGPASSWORD=e.get('DB_PASSWORD', ''))
        chung = [psql, '-q', '-h', e.get('DB_HOST', 'localhost'), '-p', e.get('DB_PORT', '5432'), '-U', user]
        so_bang = chay_lenh(chung + ['-d', db, '-tAc', "SELECT count(*) FROM information_schema.tables WHERE table_schema='public'"],
                            env=moi_truong)
        if so_bang.returncode == 0 and so_bang.stdout.strip() not in ('', '0'):
            canh_bao(f'CSDL {db} đã có dữ liệu: KHÔNG ghi đè.'); return
        if so_bang.returncode != 0:
            chay_lenh(chung + ['-d', 'postgres', '-c', f'CREATE DATABASE "{db}"'], env=moi_truong)
        r = chay_lenh(chung + ['-d', db, '-v', 'ON_ERROR_STOP=0', '-f', sql], env=moi_truong)
    # Bản sao lưu từ pg_dump mới hơn có vài lệnh SET mà bản cũ không có: bỏ qua được.
    dong_loi = [d for d in (r.stderr or '').splitlines() if 'ERROR' in d and 'transaction_timeout' not in d]
    if dong_loi:
        canh_bao(f'Nạp xong nhưng có {len(dong_loi)} lỗi, vd: {dong_loi[0][:200]}')
    else:
        ok(f'Đã nạp dữ liệu QLĐT vào {db}.')


# ---------------------------------------------------------------- PostgreSQL, image chấm bài, build

def can_compose(e, goc):
    return la_local(e.get('DB_HOST', 'localhost')) and e.get('DB_PORT', '') == goc.get('PG_PORT')


def bat_postgres(compose):
    if chay_lenh(compose + ['ps', '--status', 'running', '-q', 'postgres']).stdout.strip():
        ok('PostgreSQL (compose) đang chạy.')
        return True
    print('    Bật PostgreSQL bằng docker compose (lần đầu tải image postgres:16-alpine) ...')
    r = subprocess.run(compose + ['up', '-d', '--wait', 'postgres'])
    if r.returncode != 0:
        # docker compose cũ không có --wait: bật rồi tự chờ pg_isready.
        if subprocess.run(compose + ['up', '-d', 'postgres']).returncode != 0:
            loi('Không bật được PostgreSQL (xem lỗi phía trên; cổng PG_PORT có bị chương trình khác giữ không?).')
            return False
        for _ in range(60):
            if chay_lenh(compose + ['exec', '-T', 'postgres', 'pg_isready', '-U', 'postgres']).returncode == 0:
                break
            time.sleep(2)
        else:
            loi('PostgreSQL không sẵn sàng sau 2 phút: xem docker compose logs postgres.')
            return False
    ok('PostgreSQL (compose) đã chạy.')
    return True


def build_image_cham(docker, a):
    ten = image_cham()
    if chay_lenh([docker, 'image', 'inspect', ten]).returncode == 0:
        ok(f'Đã có image chấm bài {ten}.')
    elif a.bo_qua_image:
        canh_bao(f'Bỏ qua build image chấm bài {ten} (--bo-qua-image): chỉ Python chạy được, ngôn ngữ khác cần image này hoặc trình biên dịch trên máy.')
        return
    else:
        print(f'    Build image chấm bài {ten} (lần đầu mất 5–10 phút) ...')
        if subprocess.run([docker, 'build', '-t', ten, DOCKERFILE_CHAM]).returncode != 0:
            canh_bao('Build image chấm bài lỗi: web vẫn chạy nhưng chưa chấm được bài (trừ Python). Chạy lại sau.')
            return
        ok(f'Đã build {ten}.')
    if chay_lenh([docker, 'volume', 'inspect', 'codedream-cache']).returncode != 0:
        chay_lenh([docker, 'volume', 'create', 'codedream-cache'])


def build(dn):
    if os.path.exists(os.path.join(QLDT, '.config', 'dotnet-tools.json')):
        r = chay_lenh([dn, 'tool', 'restore'], cwd=QLDT)
        if r.returncode != 0:
            canh_bao(f'dotnet tool restore lỗi (chỉ cần khi tạo migration): {r.stderr.strip()[:200]}')
    print('    dotnet build CodeDream.slnx ...')
    r = subprocess.run([dn, 'build', SLN, '-v', 'q', '--nologo'], cwd=GOC)
    if r.returncode != 0:
        dung('Build lỗi (xem phía trên).')
    ok('Build xong.')


# ---------------------------------------------------------------- lệnh "cai"

def cai(th, a):
    print(f'Thương hiệu {th.ten}: API QLĐT {th.url_api}, web QLĐT {th.url_web}, web học code {th.url_hoc}')
    buoc('1. Kiểm tra máy')
    ok(f'Python {sys.version.split()[0]}')
    dn = kiem_tra_dotnet()
    if not dn:
        dung('Cài .NET 10 SDK rồi chạy lại.')
    docker = tim_docker()
    tt_docker = trang_thai_docker(docker)
    {'chay': lambda: ok('Docker đang chạy'),
     'tat': lambda: canh_bao('Docker đã cài nhưng chưa chạy'),
     'quyen': lambda: canh_bao('Docker không cho người dùng này gọi (thêm vào nhóm docker: sudo usermod -aG docker "$USER", rồi đăng nhập lại)'),
     'thieu': lambda: canh_bao('Chưa cài Docker')}[tt_docker]()

    tam = sql = None
    try:
        buoc('2. File cấu hình')
        goc = cau_hinh_goc(docker)
        if a.goi:
            tam, goi = giai_nen_goi(os.path.abspath(a.goi))
            sql = khoi_phuc_file(th, goi, a, goc)
        e, _ = tao_env_api(th, a, goc)
        tot = kiem_tra_env(th, e, goc)

        buoc('3. PostgreSQL')
        compose_dung = None
        if can_compose(e, goc):
            if tt_docker == 'thieu':
                dung(f'Cần Docker để chạy PostgreSQL. Cài: {huong_dan_cai("docker")}')
            if tt_docker == 'quyen':
                dung('Docker không cho người dùng này gọi: sudo usermod -aG docker "$USER", đăng xuất rồi đăng nhập lại.')
            if tt_docker == 'tat':
                if bat_docker(docker):
                    tt_docker = 'chay'
                else:
                    dung('Docker chưa chạy: mở Docker Desktop (Linux: sudo systemctl start docker) rồi chạy lại.')
                ok('Docker đang chạy')
            compose_dung = lenh_compose(docker)
            if not compose_dung:
                dung('Không có docker compose. Cập nhật Docker Desktop (Linux: sudo apt-get install -y docker-compose-v2).')
            if not bat_postgres(compose_dung):
                sys.exit(1)
        else:
            host, cong = e.get('DB_HOST', 'localhost'), e.get('DB_PORT', '5432')
            ok(f'Dùng PostgreSQL có sẵn ở {host}:{cong} (theo {th.env}).')
            if la_local(host) and not cong_mo(cong):
                canh_bao(f'Chưa có gì nghe ở localhost:{cong}: bật PostgreSQL trước khi chạy API.')
        if sql:
            nap_csdl(th, sql, compose_dung)
    finally:
        if tam:
            shutil.rmtree(tam, ignore_errors=True)

    buoc('4. Khoá tích hợp QLĐT ↔ web học code, lớp học online')
    tot = dong_bo_khoa(th) and tot
    tot = dong_bo_khoa_online(th) and tot

    buoc('5. Image chấm bài (Docker)')
    if tt_docker == 'chay':
        build_image_cham(docker, a)
    else:
        canh_bao('Docker chưa chạy nên bỏ qua image chấm bài: web học code vẫn chạy, nhưng chỉ Python chạy được '
                 '(hoặc ngôn ngữ đã cài trình biên dịch trên máy).')

    buoc('6. Build')
    build(dn)
    if not tot:
        dung('Sửa các mục ✗ ở trên rồi chạy lại.')

    buoc('7. Mô hình AI cho trình duyệt (giám sát lớp online)')
    cai_mo_hinh_trinh_duyet()
    return dn


# ---------------------------------------------------------------- giám sát AI: mô hình cho trình duyệt học sinh

def thieu_lib_ai():
    """Các file còn thiếu trong wwwroot/lib (đường dẫn tương đối)."""
    return [f'{thu_muc}/{f}' for thu_muc, ds in FILE_LIB_AI for f in ds
            if not os.path.isfile(os.path.join(LIB_ONLINE, thu_muc, *f.split('/')))]


def tim_node():
    """Node.js ≥ 18 (script tải dùng fetch có sẵn). Không có / cũ quá → None."""
    node = shutil.which('node')
    if not node:
        return None
    m = re.match(r'v(\d+)', chay_lenh([node, '--version']).stdout.strip())
    return node if m and int(m.group(1)) >= 18 else None


def cai_mo_hinh_trinh_duyet():
    """Chạy node hoc-online/nhan-dien-web/tai-mo-hinh.mjs (idempotent, kiểm sha256). Lỗi → chỉ cảnh báo, không dừng cài."""
    node = tim_node()
    if not node:
        canh_bao('Không thấy Node.js ≥ 18 để tải mô hình AI cho trình duyệt (giám sát lớp online): bỏ qua. '
                 'Lớp online vẫn chạy; cài Node.js rồi chạy lại cai.')
        return False
    if not os.path.isfile(TAI_MO_HINH_WEB):
        canh_bao(f'Không thấy {os.path.relpath(TAI_MO_HINH_WEB, GOC)}: bỏ qua tải mô hình AI cho trình duyệt.')
        return False
    print('    Tải / kiểm tra thư viện + mô hình AI cho trình duyệt (lần đầu khoảng 60 MB) ...')
    r = subprocess.run([node, TAI_MO_HINH_WEB], cwd=os.path.dirname(TAI_MO_HINH_WEB))
    thieu = thieu_lib_ai()
    if r.returncode != 0 or thieu:
        canh_bao('Tải mô hình AI cho trình duyệt lỗi (thiếu mạng?)' + (f', còn thiếu: {", ".join(thieu)}' if thieu else '')
                 + '. Chạy lại cai sau; lớp online vẫn chạy.')
        return False
    ok('Thư viện + mô hình AI cho trình duyệt đã đủ (wwwroot/lib)')
    return True


# ---------------------------------------------------------------- bật server

def lenh_dich_vu(th, ten, dn, khong_build=False):
    """(lệnh, thư mục chạy, biến môi trường thêm) của một server."""
    nb = ['--no-build'] if khong_build else []
    if ten == 'api':
        # ENV_FILE chọn file cấu hình của thương hiệu; chạy trong thư mục API để LUU_TRU_DIR tương đối vẫn như cũ.
        return [dn, 'run', '--project', API, '--no-launch-profile', *nb], API, {'ENV_FILE': th.file_env}
    if ten == 'web':
        # Máy chủ dev của Blazor gửi ASPNETCORE_ENVIRONMENT qua header Blazor-Environment; wwwroot/index.html đọc header đó
        # rồi bật Blazor với môi trường ấy → wwwroot/appsettings.<env>.json.
        return ([dn, 'run', '--project', WEB, '--no-launch-profile', *nb, '--', '--urls', th.url_web], WEB,
                {'ASPNETCORE_ENVIRONMENT': th.moi_truong})
    if ten == 'online':
        # Khoá tích hợp và địa chỉ QLĐT truyền qua biến môi trường (ASP.NET đọc Qldt__...), ghi đè bi-mat*.json.
        them = {'ASPNETCORE_ENVIRONMENT': th.moi_truong_online, 'Qldt__DiaChiApi': f'{th.url_api}/api/v1'}
        khoa = khoa_qldt(th)
        if khoa:
            them['Qldt__KhoaTichHop'] = khoa
        # Khoá LiveKit của compose (hoc-online/livekit/.env), cũng ghi đè bi-mat*.json.
        lk = doc_env(ENV_LIVEKIT)
        if lk.get('LIVEKIT_API_KEY') and len(lk.get('LIVEKIT_API_SECRET', '')) >= 32:
            them['LiveKit__ApiKey'], them['LiveKit__ApiSecret'] = lk['LIVEKIT_API_KEY'], lk['LIVEKIT_API_SECRET']
        return ([dn, 'run', '--project', APP_ONLINE, '--no-launch-profile', *nb, '--',
                 '--environment', th.moi_truong_online, '--urls', f'http://0.0.0.0:{th.online}'], APP_ONLINE, them)
    lenh = [dn, 'run', '--project', APP_HOC, '--no-launch-profile', *nb]
    if th.tham_so_hoc:
        lenh += ['--', *th.tham_so_hoc]
    return lenh, APP_HOC, {'ASPNETCORE_ENVIRONMENT': 'Development'}


def moi_truong_con(them):
    env = dict(os.environ)
    for k in ('ENV_FILE', 'ASPNETCORE_ENVIRONMENT', 'DOTNET_ENVIRONMENT', 'ASPNETCORE_URLS'):
        env.pop(k, None)
    env.update(them)
    return env


def chay_mot(th, ten, a):
    """Bật một server ở cửa sổ này (cho .claude/launch.json): chuẩn bị tối thiểu, không build lại toàn bộ."""
    dn = tim_dotnet()
    if not dn:
        dung(f'Không thấy dotnet. Cài .NET 10 SDK: {huong_dan_cai("dotnet")}')
    if ten in ('api', 'hoc'):
        docker = tim_docker()
        goc = cau_hinh_goc(docker)
        e, _ = tao_env_api(th, a, goc)
        if ten == 'api':
            kiem_tra_env(th, e, goc)
            if can_compose(e, goc):
                tt = trang_thai_docker(docker)
                if tt == 'tat' and bat_docker(docker):
                    tt = 'chay'
                compose = lenh_compose(docker) if tt == 'chay' else None
                if not compose or not bat_postgres(compose):
                    dung('Không bật được PostgreSQL của compose (cần Docker đang chạy). Chạy: python3 scripts/codedream.py kiem-tra')
        dong_bo_khoa(th)
    if ten == 'online':
        dong_bo_khoa_livekit(*khoa_livekit())  # cả khi chưa có Docker: web ngoài Development không chạy với khoá thử
        docker = tim_docker()
        tt = trang_thai_docker(docker)
        if tt == 'tat' and bat_docker(docker):
            tt = 'chay'
        if tt != 'chay' or not bat_livekit(docker):
            canh_bao('LiveKit chưa chạy: web lớp học online vẫn bật nhưng chưa vào phòng / ghi hình được (cần Docker).')
        if not os.path.exists(th.file_env):
            canh_bao(f'Chưa có {th.env} của QLĐT nên chưa có khoá tích hợp: chạy python3 scripts/codedream.py cai trước.')
        dong_bo_khoa_online(th)
        if thieu_lib_ai():
            canh_bao('Thiếu thư viện / mô hình AI trong wwwroot/lib (chạy python3 scripts/codedream.py cai): '
                     'lớp online vẫn chạy, máy học sinh báo "Máy chủ thiếu mô hình AI".')
    lenh, cwd, them = lenh_dich_vu(th, ten, dn)
    env = moi_truong_con(them)
    sys.stdout.flush()
    if not WIN:
        os.chdir(cwd)
        os.execve(dn, lenh, env)
    p = subprocess.Popen(lenh, cwd=cwd, env=env)
    while True:
        try:
            sys.exit(p.wait())
        except KeyboardInterrupt:
            continue  # Ctrl+C cũng tới server con (cùng cửa sổ): chờ nó tự tắt.


def duoi_log(duong, so_dong=25):
    try:
        with open(duong, encoding='utf-8', errors='replace') as f:
            dong = f.readlines()[-so_dong:]
        print(''.join('      ' + d for d in dong).rstrip())
    except OSError:
        pass


def api_san_sang(cong):
    for duong in ('/api/v1/health', '/health', '/'):
        try:
            with urllib.request.urlopen(f'http://127.0.0.1:{cong}{duong}', timeout=3) as r:
                if r.status < 500:
                    return True
        except urllib.error.HTTPError as e:
            if e.code < 500:
                return True
        except (OSError, ValueError):
            pass
    return False


def tat(ps):
    for ten, p, _ in ps:
        if p.poll() is None:
            try:
                if WIN:
                    os.kill(p.pid, signal.CTRL_BREAK_EVENT)
                else:
                    # SIGTERM chứ không phải SIGINT: khi script chạy nền (nohup, &) SIGINT bị bỏ qua và server con
                    # thừa hưởng điều đó nên không tắt êm. ASP.NET tắt êm với SIGTERM như với Ctrl+C.
                    os.killpg(p.pid, signal.SIGTERM)
            except OSError:
                pass
    han = time.time() + 15
    for ten, p, _ in ps:
        try:
            p.wait(max(0.1, han - time.time()))
        except subprocess.TimeoutExpired:
            if WIN:
                chay_lenh(['taskkill', '/T', '/F', '/PID', str(p.pid)])
            else:
                try: os.killpg(p.pid, signal.SIGKILL)
                except OSError: pass
            p.wait()


def chay_tat_ca(th, a):
    dn = cai(th, a)
    buoc('8. LiveKit (lớp học online)')
    dich_vu = [('api', 'API QLĐT', th.api), ('web', 'Web QLĐT', th.web), ('hoc', 'Web học code', th.hoc)]
    docker = tim_docker()
    if trang_thai_docker(docker) != 'chay':
        canh_bao('Docker chưa chạy: bỏ qua lớp học online (cần LiveKit trong Docker).')
    elif cong_mo(th.online):
        canh_bao(f'Cổng {th.online} đang có chương trình khác giữ: bỏ qua lớp học online (có thể đang chạy sẵn).')
    elif bat_livekit(docker):
        dich_vu.append(('online', 'Lớp học online', th.online))
    else:
        canh_bao('Bỏ qua lớp học online, vẫn bật các server còn lại.')
    buoc('9. Bật server (Ctrl+C để tắt tất cả)')
    dang_giu = [f'{c} ({nhan})' for _, nhan, c in dich_vu if cong_mo(c)]
    if dang_giu:
        dung(f'Cổng đang có chương trình khác giữ: {", ".join(dang_giu)}. Tắt nó trước (có thể là server {th.ten} đang chạy sẵn).')
    os.makedirs(THU_MUC_LOG, exist_ok=True)

    def ngat(*_):
        raise KeyboardInterrupt
    if not WIN:
        signal.signal(signal.SIGTERM, ngat)
        signal.signal(signal.SIGHUP, ngat)

    ps, file_log = [], []
    ma_thoat = 0
    try:
        for ten, nhan, cong in dich_vu:
            lenh, cwd, them = lenh_dich_vu(th, ten, dn, khong_build=True)
            log = os.path.join(THU_MUC_LOG, f'{th.ma}-{ten}.log')
            f = open(log, 'a', encoding='utf-8')
            f.write(f'\n===== {datetime.now():%Y-%m-%d %H:%M:%S} {" ".join(lenh)}\n'); f.flush()
            file_log.append(f)
            kw = dict(creationflags=subprocess.CREATE_NEW_PROCESS_GROUP) if WIN else dict(start_new_session=True)
            p = subprocess.Popen(lenh, cwd=cwd, env=moi_truong_con(them), stdout=f, stderr=subprocess.STDOUT,
                                 stdin=subprocess.DEVNULL, **kw)
            ps.append((nhan, p, log))
            print(f'  → {nhan} (log: {os.path.relpath(log, GOC)})')
            # Chờ API lên trước (lần đầu tự tạo CSDL, migrate, seed) rồi mới bật web.
            han = time.time() + (300 if ten == 'api' else 180)
            while time.time() < han:
                if p.poll() is not None:
                    loi(f'{nhan} dừng ngay khi khởi động. Cuối log:')
                    duoi_log(log)
                    if ten == 'api':
                        print('    Hay gặp: sai DB_PASSWORD (khác PG_PASSWORD của compose), PostgreSQL chưa chạy, cổng bị giữ.')
                    raise SystemExit(1)
                if (api_san_sang(cong) if ten == 'api' else cong_mo(cong)):
                    break
                time.sleep(1)
            else:
                canh_bao(f'{nhan} chưa mở cổng {cong} sau {300 if ten == "api" else 180} giây; vẫn tiếp tục, xem log.')
        e = doc_env(th.file_env)
        print(f'\n  {th.ten} đã chạy:')
        print(f'    Web QLĐT       {th.url_web}')
        print(f'    Web học code   {th.url_hoc}')
        if any(t == 'online' for t, _, _ in dich_vu):
            print(f'    Lớp học online {th.url_online}')
        print(f'    API QLĐT       {th.url_api}/api/v1')
        print(f'    Đăng nhập QLĐT lần đầu: {e.get("ADMIN_PHONE", "admin")} / {e.get("ADMIN_PASSWORD", "(xem ADMIN_PASSWORD trong " + th.env + ")")}'
              '  (đã đổi trên web thì dùng mật khẩu mới)')
        print('  Ctrl+C để tắt tất cả.')
        while True:
            for nhan, p, log in list(ps):
                if p.poll() is not None:
                    loi(f'{nhan} đã dừng (mã {p.returncode}). Cuối log:')
                    duoi_log(log)
                    raise SystemExit(1)
            time.sleep(1)
    except KeyboardInterrupt:
        print('\n  Đang tắt ...')
    except SystemExit as e:
        ma_thoat = e.code if isinstance(e.code, int) else 1
    finally:
        signal.signal(signal.SIGINT, signal.SIG_IGN)  # Ctrl+C lần hai không cắt ngang lúc đang tắt (cả Windows)
        tat(ps)
        for f in file_log:
            f.close()
        print('  Đã tắt các server.')
    sys.exit(ma_thoat)


# ---------------------------------------------------------------- lệnh "kiem-tra"

def kiem_tra(th):
    print(f'Thương hiệu {th.ten}: API QLĐT {th.url_api}, web QLĐT {th.url_web}, web học code {th.url_hoc}')
    tot = True
    buoc('Phần mềm')
    ok(f'Python {sys.version.split()[0]}')
    if not kiem_tra_dotnet():
        tot = False
    docker = tim_docker()
    tt = trang_thai_docker(docker)
    if tt == 'chay':
        ok('Docker đang chạy' + ('' if lenh_compose(docker) else ' (nhưng thiếu docker compose)'))
    elif tt == 'tat':
        canh_bao('Docker đã cài nhưng chưa chạy (mở Docker Desktop; Linux: sudo systemctl start docker)')
    elif tt == 'quyen':
        canh_bao('Docker không cho người dùng này gọi: sudo usermod -aG docker "$USER", rồi đăng nhập lại')
    else:
        canh_bao(f'Chưa cài Docker: {huong_dan_cai("docker")}')

    buoc('Cấu hình')
    goc = cau_hinh_goc(docker, chi_doc=True)
    if os.path.exists(ENV_GOC):
        ok(f'{os.path.relpath(ENV_GOC, GOC)}: PG_PORT={goc.get("PG_PORT")}, PG_PASSWORD {"đã đặt" if goc.get("PG_PASSWORD") else "TRỐNG"}')
    else:
        canh_bao(f'Chưa có {os.path.relpath(ENV_GOC, GOC)} (lệnh cai sẽ tạo).')
    e = {}
    if os.path.exists(th.file_env):
        e = doc_env(th.file_env)
        ok(f'{os.path.relpath(th.file_env, GOC)}')
        if not kiem_tra_env(th, e, goc):
            tot = False
    else:
        canh_bao(f'Chưa có {os.path.relpath(th.file_env, GOC)} (lệnh cai sẽ tạo từ {th.mau}).')
    if os.path.exists(th.file_api_keys):
        try:
            k = doc_json(th.file_api_keys)
            ok(f'{os.path.relpath(th.file_api_keys, GOC)}: ' + ('có API key AI' if co_key_ai(k) else 'chưa có API key AI (Robo chạy chế độ thử)'))
            khoa_hoc, khoa_qldt = (k.get('Qldt') or {}).get('KhoaTichHop', ''), e.get('TICH_HOP_HOC_CODE_KEY', '')
            if khoa_hoc and khoa_qldt == khoa_hoc:
                ok('Khoá tích hợp QLĐT ↔ web học code khớp.')
            elif khoa_hoc and khoa_qldt and not re.fullmatch(r'<.*>', khoa_qldt):
                loi('Khoá tích hợp lệch giữa QLĐT và web học code.'); tot = False
            else:
                canh_bao('Khoá tích hợp còn trống ở một bên (lệnh cai sẽ điền).')
        except ValueError:
            loi(f'{th.file_api_keys} không phải JSON hợp lệ.'); tot = False
    else:
        canh_bao(f'Chưa có {os.path.relpath(th.file_api_keys, GOC)} (lệnh cai sẽ tạo).')
    ten_bi_mat = os.path.relpath(th.file_bi_mat_online, GOC)
    if os.path.exists(th.file_bi_mat_online):
        try:
            k = doc_json(th.file_bi_mat_online)
            khoa_on = ((k.get('Qldt') or {}).get('KhoaTichHop') or '') if isinstance(k, dict) else ''
            khoa_ql = e.get('TICH_HOP_HOC_CODE_KEY', '')
            if khoa_on and khoa_on == khoa_ql:
                ok(f'{ten_bi_mat}: khoá tích hợp khớp QLĐT.')
            elif khoa_on and khoa_ql and not re.fullmatch(r'<.*>', khoa_ql):
                loi(f'{ten_bi_mat}: khoá tích hợp lệch với QLĐT.'); tot = False
            else:
                canh_bao(f'{ten_bi_mat}: khoá tích hợp còn trống (lệnh cai sẽ điền; chạy bằng script thì khoá truyền qua biến môi trường).')
        except (ValueError, AttributeError):
            loi(f'{ten_bi_mat} không phải JSON hợp lệ.'); tot = False
    else:
        canh_bao(f'Chưa có {ten_bi_mat} (lệnh cai sẽ tạo; chạy bằng script thì khoá truyền qua biến môi trường).')

    buoc('Dịch vụ')
    if e:
        host, cong = e.get('DB_HOST', 'localhost'), e.get('DB_PORT', '5432')
        nguon = 'compose' if can_compose(e, goc) else 'có sẵn'
        if not la_local(host):
            ok(f'PostgreSQL {nguon} ở {host}:{cong} (không kiểm tra máy khác)')
        elif cong_mo(cong):
            ok(f'PostgreSQL ({nguon}) đang nghe localhost:{cong}')
        else:
            canh_bao(f'PostgreSQL ({nguon}) chưa chạy ở localhost:{cong}' + (' (lệnh cai sẽ bật)' if nguon == 'compose' else ''))
    if tt == 'chay':
        ten = image_cham()
        if chay_lenh([docker, 'image', 'inspect', ten]).returncode == 0:
            ok(f'Image chấm bài {ten}')
        else:
            canh_bao(f'Chưa có image chấm bài {ten} (lệnh cai sẽ build).')
        compose_lk = lenh_compose_livekit(docker)
        dang = chay_lenh(compose_lk + ['ps', '--status', 'running', '--services'],
                         env=dict(os.environ, LIVEKIT_NODE_IP=os.environ.get('LIVEKIT_NODE_IP', '127.0.0.1'))).stdout.split() \
            if compose_lk else []
        if ('duong-ham' if livekit_o_vps() else 'livekit') in dang and 'egress' in dang:
            ok('Đường hầm tới LiveKit trên VPS + ghi hình đang chạy' if livekit_o_vps() else 'LiveKit + ghi hình (compose hoc-online) đang chạy')
        else:
            canh_bao('LiveKit + ghi hình chưa chạy (lệnh chay / online sẽ bật)')
    buoc('Giám sát AI (mô hình chạy trên trình duyệt học sinh)')
    if tim_node():
        ok('Node.js ≥ 18 (để tải mô hình AI cho trình duyệt)')
    else:
        canh_bao('Chưa có Node.js ≥ 18: lệnh cai sẽ không tải được mô hình AI cho trình duyệt (không bắt buộc)')
    for thu_muc, ds in FILE_LIB_AI:
        thieu = [f for f in ds if not os.path.isfile(os.path.join(LIB_ONLINE, thu_muc, *f.split('/')))]
        if thieu:
            canh_bao(f'Thiếu wwwroot/lib/{thu_muc}: {", ".join(thieu)} (lệnh cai sẽ tải)')
        else:
            ok(f'wwwroot/lib/{thu_muc}')
    for c, nhan in ((th.api, 'API QLĐT'), (th.web, 'web QLĐT'), (th.hoc, 'web học code'), (th.online, 'lớp học online'),
                    (7880, 'LiveKit')):
        print(f'  • Cổng {c} ({nhan}): {"đang có chương trình nghe" if cong_mo(c) else "trống"}')
    print('\n' + ('Máy sẵn sàng (mục ! sẽ được lệnh cai xử lý).' if tot else 'Có mục ✗ cần sửa.'))
    return 0 if tot else 1


# ---------------------------------------------------------------- main

def main():
    for s in (sys.stdout, sys.stderr):
        try:
            s.reconfigure(encoding='utf-8', errors='replace', line_buffering=True)
        except (AttributeError, ValueError):
            pass
    ap = argparse.ArgumentParser(prog='codedream.py', description='Cài và chạy QLĐT + web học code + lớp học online (CodeDream / DeepCode).')
    ap.add_argument('lenh', choices=['cai', 'chay', 'api', 'web', 'hoc', 'online', 'nhan-dien', 'kiem-tra'],
                    help='cai: chuẩn bị máy; chay: cai rồi bật mọi server; api/web/hoc/online: bật một server; '
                         'kiem-tra: chỉ báo tình trạng; nhan-dien: đã bỏ (AI chạy trên trình duyệt học sinh)')
    ap.add_argument('--thuong-hieu', choices=list(THUONG_HIEU), default='codedream')
    ap.add_argument('--goi', help='file .tar.gz do hoc-code/trien-khai/dong-goi-tu-mac.sh tạo (chỉ cai/chay)')
    ap.add_argument('--db-ngoai', action='store_true', help='dùng PostgreSQL có sẵn thay cho compose (khi tạo file cấu hình mới)')
    ap.add_argument('--db-host', default='localhost')
    ap.add_argument('--db-port', type=int, default=5432)
    ap.add_argument('--db-user', default='postgres')
    ap.add_argument('--bo-qua-image', action='store_true', help='không build image chấm bài Docker')
    a = ap.parse_args()
    if a.goi and a.lenh not in ('cai', 'chay'):
        ap.error('--goi chỉ dùng với cai hoặc chay')
    if a.lenh == 'nhan-dien':
        # (v6) Không còn sidecar: mọi mô hình chạy trên trình duyệt học sinh. Sidecar cũ đang chạy (nếu có) không bị tắt.
        print('Đã bỏ: AI chạy trên trình duyệt học sinh (máy chủ không còn chạy mô hình nào). '
              'Tải mô hình cho trình duyệt: python3 scripts/codedream.py cai')
        sys.exit(0)
    th = ThuongHieu(a.thuong_hieu)
    if a.lenh == 'kiem-tra':
        sys.exit(kiem_tra(th))
    if a.lenh == 'cai':
        cai(th, a)
        print(f'\nXong. Bật mọi server: python3 scripts/codedream.py chay --thuong-hieu {th.ma}')
    elif a.lenh == 'chay':
        chay_tat_ca(th, a)
    else:
        chay_mot(th, a.lenh, a)


if __name__ == '__main__':
    try:
        main()
    except KeyboardInterrupt:
        print()
        sys.exit(130)
