import json, random
random.seed(1701)
# Tránh điểm nằm đúng trên cạnh của nút (đề không nói rõ cạnh tính trúng hay trượt).
def ok(x, y, w, h, px, py):
    return px not in (x, x + w) and py not in (y, y + h)
tests = []
def add(x, y, w, h, px, py):
    assert 0 <= x <= 1000 and 0 <= y <= 1000 and 1 <= w <= 500 and 1 <= h <= 500
    assert 0 <= px <= 2000 and 0 <= py <= 2000 and ok(x, y, w, h, px, py)
    s = f"{x} {y} {w} {h}\n{px} {py}\n"
    if s not in tests and s != "300 260 200 58\n350 300\n":
        tests.append(s)
add(300, 260, 200, 58, 100, 100)      # trượt trên trái
add(300, 260, 200, 58, 301, 261)      # sát góc trên trái, bên trong
add(300, 260, 200, 58, 499, 317)      # sát góc dưới phải, bên trong
add(300, 260, 200, 58, 501, 300)      # vừa ra ngoài bên phải
add(300, 260, 200, 58, 400, 319)      # vừa ra ngoài bên dưới
add(300, 260, 200, 58, 400, 259)      # vừa ra ngoài bên trên
add(300, 260, 200, 58, 299, 280)      # vừa ra ngoài bên trái
add(0, 0, 2, 2, 1, 1)                 # nút nhỏ ở gốc, trúng
add(0, 0, 500, 500, 2000, 2000)       # xa hẳn
add(1000, 1000, 500, 500, 1250, 1499) # nút lớn nhất ở góc
add(1000, 1000, 500, 500, 1600, 1200) # trượt ngang
add(10, 20, 30, 40, 25, 70)           # trượt dưới nhưng x trong
add(10, 20, 30, 40, 50, 30)           # trượt phải nhưng y trong
while len(tests) < 18:
    x, y = random.randint(0, 1000), random.randint(0, 1000)
    w, h = random.randint(2, 500), random.randint(2, 500)
    if random.random() < 0.5:
        px, py = random.randint(x + 1, x + w - 1), random.randint(y + 1, y + h - 1)
    else:
        px, py = random.randint(0, 2000), random.randint(0, 2000)
    if ok(x, y, w, h, px, py):
        add(x, y, w, h, px, py)
print(json.dumps(tests))
