import json, random
random.seed(2306)
NGUY = ['password = "abc"', 'API_KEY = "abc123"', 'mat_khau="12345"', 'Token=xyz', 'my_token = layToken()',
        'db_password="admin"', 'TOKEN = 42', 'cau_hinh["api_key"] = doc()', 'Password==nhap',
        '    mat_khau = input()', 'if password == "": print(1)']
AN = ['import os', 'diem = 10', '# nho doi password truoc khi nop', 'print("Xin chao")', 'x = 5  # khong co gi',
      'token_list.append(t)', 'ten = input()', 'for i in range(n):', 'def kiem_tra(mat_khau):',
      'a = b + c', 'return tong', 'print(api_key)', 'apikey = 1', 'pass_word = "x"', 'x = "token"',
      'mat khau = 1', '}', 'x']
def test(n, p):
    return f"{n}\n" + "".join((random.choice(NGUY) if random.random() < p else random.choice(AN)) + "\n" for _ in range(n))
ds = [
    "1\nimport os\n",
    "1\npassword=1\n",
    "1\nx = password\n",
    "1\n=token\n",
    "1\nPaSsWoRd = 'a'\n",
    "2\nx = token; y = 2\napi_key\n",
    "3\na = 1\nb = 2\nc = 3\n",
    "3\ntoken = 1\ntoken = 2\ntoken = 3\n",
    "2\nprint(\"mat_khau\") # =\nx\n",
    "1\nmatkhau = 1\n",
]
for n, p in [(5, 0.4), (8, 0.0), (10, 1.0), (20, 0.3), (50, 0.5), (100, 0.2), (100, 0.0), (100, 1.0)]:
    ds.append(test(n, p))
print(json.dumps(ds))
