#!/usr/bin/env python3
"""Cài DeepCode trên máy mới: QLĐT (API 4080, web 4000) và web học code (4100).

Cần sẵn: .NET 10 SDK, PostgreSQL đang chạy, Python 3, và hai repo đặt cạnh nhau:
    <thư mục>/DeepCode-HocCode   (repo CodeDream-HocCode, nhánh deepcode)
    <thư mục>/DeepCode-QLDT      (repo Kinh-Doanh-CodeDream, nhánh deepcode)

Chạy:
    python3 DeepCode-HocCode/trien-khai/deepcode-may-moi.py          # kiểm tra máy + tạo file cấu hình
    python3 DeepCode-HocCode/trien-khai/deepcode-may-moi.py --chay   # ... rồi bật cả 3 server (Ctrl+C để tắt)
(Windows: dùng `py` hoặc `python` thay cho `python3`.)

Script tạo hai file KHÔNG nằm trong git, nếu chưa có:
    DeepCode-QLDT/src/CodeDream.Api/.env                      (từ .env.deepcode.example, khoá ngẫu nhiên)
    DeepCode-HocCode/src/CodeDream.HocCode/api-keys.deepcode.json
File đã có thì giữ nguyên, chỉ báo chỗ sai và đồng bộ khoá tích hợp giữa hai file.
Chạy lại bao nhiêu lần cũng được.
"""
import argparse, getpass, json, os, re, secrets, shutil, signal, socket, subprocess, sys, time

HOC = os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))
WEB_HOC = os.path.join(HOC, 'src', 'CodeDream.HocCode')
FILE_KEY = os.path.join(WEB_HOC, 'api-keys.deepcode.json')
WIN = os.name == 'nt'

def ok(s): print(f'  ✓ {s}')
def canh_bao(s): print(f'  ! {s}')
def loi(s): print(f'  ✗ {s}')


def ghi_bi_mat(duong, noi_dung):
    with open(duong, 'w', encoding='utf-8', newline='\n') as f:
        f.write(noi_dung)
    if not WIN:
        os.chmod(duong, 0o600)


def cong_mo(cong, host='127.0.0.1'):
    with socket.socket() as s:
        s.settimeout(0.5)
        return s.connect_ex((host, cong)) == 0


def kiem_tra_may(qldt, db_port):
    print('1. Kiểm tra máy')
    tot = True
    dn = shutil.which('dotnet')
    if not dn:
        loi('Không thấy lệnh dotnet. Cài .NET 10 SDK: https://dotnet.microsoft.com/download'); tot = False
    else:
        sdk = subprocess.run([dn, '--list-sdks'], capture_output=True, text=True).stdout
        if re.search(r'^10\.', sdk, re.M): ok('.NET 10 SDK')
        else: loi('Chưa có .NET 10 SDK (dotnet --list-sdks không có bản 10.x).'); tot = False
    ok(f'Python {sys.version.split()[0]}')
    if os.path.isdir(os.path.join(qldt, 'src', 'CodeDream.Api')): ok(f'Repo QLĐT: {qldt}')
    else: loi(f'Không thấy repo QLĐT ở {qldt}. Clone nhánh deepcode của Kinh-Doanh-CodeDream vào đó, hoặc truyền --qldt <đường dẫn>.'); tot = False
    if cong_mo(db_port): ok(f'PostgreSQL đang nghe cổng {db_port}')
    else: loi(f'Không kết nối được PostgreSQL ở localhost:{db_port}. Bật PostgreSQL trước.'); tot = False
    for c, ten in ((4080, 'API QLĐT'), (4000, 'web QLĐT'), (4100, 'web học code')):
        if cong_mo(c): canh_bao(f'Cổng {c} ({ten}) đang có chương trình khác giữ. Tắt nó trước khi bật DeepCode.')
    return tot


def doc_env(duong):
    kq = {}
    for dong in open(duong, encoding='utf-8'):
        m = re.match(r'\s*([A-Z_][A-Z0-9_]*)\s*=(.*)$', dong)
        if m: kq[m.group(1)] = m.group(2).strip()
    return kq


def hoi_mat_khau(nhan, mac_dinh=None):
    while True:
        v = getpass.getpass(f'   {nhan}' + (f' (Enter = {mac_dinh})' if mac_dinh else '') + ': ')
        if v or mac_dinh is not None:
            return v or mac_dinh


def tao_env(qldt, a):
    print('2. File .env của QLĐT')
    duong = os.path.join(qldt, 'src', 'CodeDream.Api', '.env')
    mau = os.path.join(qldt, 'src', 'CodeDream.Api', '.env.deepcode.example')
    if os.path.exists(duong):
        e = doc_env(duong)
        ok(f'Đã có {duong}, giữ nguyên.')
        for k, v in (('APP_PORT', '4080'), ('DB_NAME', 'deepcode_qldt'), ('HOC_CODE_URL', 'http://localhost:4100')):
            if e.get(k) != v: canh_bao(f'{k}={e.get(k, "(không có)")}; DeepCode cần {k}={v}.')
        if not e.get('TICH_HOP_HOC_CODE_KEY'):
            canh_bao('Thiếu TICH_HOP_HOC_CODE_KEY: thêm vào .env một chuỗi ngẫu nhiên, rồi chạy lại script để đồng bộ sang web học code.')
        return e
    if not os.path.exists(mau):
        loi(f'Không thấy {mau}. Repo QLĐT có đang ở nhánh deepcode không (git pull)?'); sys.exit(1)
    db = a.db_password if a.db_password is not None else hoi_mat_khau('Mật khẩu PostgreSQL (user postgres)', 'postgres')
    admin = a.admin_password or hoi_mat_khau('Đặt mật khẩu cho tài khoản admin QLĐT')
    gia_tri = {'DB_PASSWORD': db, 'DB_PORT': str(a.db_port), 'JWT_SECRET': secrets.token_urlsafe(48),
               'ADMIN_PASSWORD': admin, 'TICH_HOP_HOC_CODE_KEY': secrets.token_urlsafe(32)}
    dong_ra = []
    for dong in open(mau, encoding='utf-8'):
        m = re.match(r'([A-Z_][A-Z0-9_]*)=', dong)
        if m and m.group(1) in gia_tri:
            dong = f'{m.group(1)}={gia_tri[m.group(1)]}\n'
        dong_ra.append(dong)
    ghi_bi_mat(duong, ''.join(dong_ra))
    ok(f'Đã tạo {duong} (JWT_SECRET và khoá tích hợp ngẫu nhiên). Đăng nhập QLĐT: admin / mật khẩu vừa đặt.')
    return doc_env(duong)


def tao_api_keys(env, a):
    print('3. File api-keys.deepcode.json của web học code')
    if os.path.exists(FILE_KEY):
        k = json.load(open(FILE_KEY, encoding='utf-8'))
        ok(f'Đã có {FILE_KEY}.')
    else:
        # Giống ApiKeyFile mặc định trong src/CodeDream.HocCode/AI/ApiKeyFile.cs.
        k = {'Gemini': {'ApiKey': '', 'ModelRe': 'gemini-3.1-flash-lite', 'ModelVua': 'gemini-3.8-flash', 'ModelManh': 'gemini-3.8-flash'},
             'Claude': {'ApiKey': '', 'ModelRe': 'claude-haiku-5-5', 'ModelVua': 'claude-haiku-5-5', 'ModelManh': 'claude-sonnet-5-5'},
             'Qldt': {'KhoaTichHop': ''}, 'TuyenSinh': {'KhoaTichHop': '', 'ChoChamKhongCachLy': False}}
    khoa = env.get('TICH_HOP_HOC_CODE_KEY', '')
    k.setdefault('Qldt', {})
    if khoa and k['Qldt'].get('KhoaTichHop') != khoa:
        k['Qldt']['KhoaTichHop'] = khoa
        ok('Đặt Qldt.KhoaTichHop trùng TICH_HOP_HOC_CODE_KEY của QLĐT.')
    elif khoa:
        ok('Khoá tích hợp đã khớp với QLĐT.')
    if not any(k.get(b, {}).get('ApiKey') for b in ('Gemini', 'Claude')) and not a.khong_hoi:
        v = getpass.getpass('   API key Gemini cho Robo (Enter để bỏ qua, điền sau trong file): ').strip()
        if v: k.setdefault('Gemini', {})['ApiKey'] = v
    if not any(k.get(b, {}).get('ApiKey') for b in ('Gemini', 'Claude')):
        canh_bao('Chưa có API key AI: web vẫn chạy, gợi ý soạn sẵn vẫn dùng được, nhưng "Phân tích lỗi sai" cần key.')
    ghi_bi_mat(FILE_KEY, json.dumps(k, ensure_ascii=False, indent=2) + '\n')
    return k


def lenh_chay(qldt):
    return [
        ('API QLĐT  http://localhost:4080', os.path.join(qldt, 'src', 'CodeDream.Api'), ['dotnet', 'run', '--no-launch-profile']),
        ('Web QLĐT  http://localhost:4000', qldt, ['dotnet', 'run', '--project', os.path.join('src', 'CodeDream.Web')]),
        ('Web học code  http://localhost:4100', HOC, ['dotnet', 'run', '--project', os.path.join('src', 'CodeDream.HocCode'),
                                                     '--no-launch-profile', '--', '--environment', 'DeepCode']),
    ]


def in_lenh(qldt):
    print('4. Bật server (mỗi lệnh một cửa sổ terminal, bật API trước), hoặc chạy lại script với --chay')
    for ten, cwd, lenh in lenh_chay(qldt):
        print(f'   # {ten}\n   cd "{cwd}"\n   {" ".join(lenh)}\n')


def chay_tat_ca(qldt):
    print('4. Bật 3 server (Ctrl+C để tắt tất cả)')
    ps = []
    try:
        for i, (ten, cwd, lenh) in enumerate(lenh_chay(qldt)):
            print(f'   → {ten}')
            ps.append(subprocess.Popen(lenh, cwd=cwd))
            if i == 0:  # API tự tạo CSDL ở lần đầu: chờ nó lên rồi mới bật web
                for _ in range(180):
                    if cong_mo(4080) or ps[0].poll() is not None: break
                    time.sleep(1)
                if ps[0].poll() is not None:
                    loi('API QLĐT dừng ngay khi khởi động: xem lỗi phía trên (thường là sai mật khẩu PostgreSQL trong .env).'); return
        print('   Mở http://localhost:4000 (QLĐT) và http://localhost:4100 (học code) khi các server báo "Now listening".')
        while all(p.poll() is None for p in ps):
            time.sleep(1)
        loi('Có server đã dừng: xem lỗi phía trên.')
    except KeyboardInterrupt:
        pass
    finally:
        for p in ps:
            if p.poll() is None:
                if WIN: p.terminate()
                else: p.send_signal(signal.SIGINT)
        for p in ps:
            try: p.wait(10)
            except subprocess.TimeoutExpired: p.kill()


def main():
    ap = argparse.ArgumentParser(description='Cài DeepCode (QLĐT 4080/4000 + học code 4100) trên máy mới.')
    ap.add_argument('--qldt', default=os.path.join(os.path.dirname(HOC), 'DeepCode-QLDT'), help='thư mục repo QLĐT (mặc định: DeepCode-QLDT cạnh repo này)')
    ap.add_argument('--db-port', type=int, default=5432)
    ap.add_argument('--db-password', help='mật khẩu PostgreSQL (không truyền thì hỏi)')
    ap.add_argument('--admin-password', help='mật khẩu admin QLĐT (không truyền thì hỏi)')
    ap.add_argument('--khong-hoi', action='store_true', help='không hỏi API key AI')
    ap.add_argument('--chay', action='store_true', help='cài xong thì bật cả 3 server')
    a = ap.parse_args()
    qldt = os.path.abspath(a.qldt)
    if not kiem_tra_may(qldt, a.db_port):
        print('\nSửa các mục ✗ ở trên rồi chạy lại.'); sys.exit(1)
    env = tao_env(qldt, a)
    tao_api_keys(env, a)
    chay_tat_ca(qldt) if a.chay else in_lenh(qldt)


if __name__ == '__main__':
    main()
