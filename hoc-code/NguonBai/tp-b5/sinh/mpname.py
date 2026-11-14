# Sinh test cho mpname
import json, random, string
random.seed(170)
T = ['  An   THANH nguyen', 'An Thanh Nguyen', 'a b c', 'BINH VAN TRAN', '   lan   thi   le   ', 'John Fitzgerald Kennedy', 'mAI aNH pHAM',
     'Z Y X']
for _ in range(7):
    w = [''.join(random.choice(string.ascii_letters) for _ in range(random.randint(1, 10))) for _ in range(3)]
    sp = lambda: ' ' * random.randint(1, 4)
    T.append(' ' * random.randint(0, 3) + sp().join([w[0], w[1]]) + sp() + w[2] + ' ' * random.randint(0, 3))
print(json.dumps([t + '\n' for t in T]))
