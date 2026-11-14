# Sinh test cho mpcap
import json, random, string
random.seed(171)
T = ['Code DReam', 'a', 'A', 'abc', 'ABC', 'Hello World', 'toan va python', 'TOAN VA PYTHON', 'aB cD eF']
for n in [50, 1000, 45000, 44999, 5000, 300]:
    s = ''.join(random.choice(string.ascii_letters + ' ') for _ in range(n))
    s = 'q' + s[1:-1] + 'Q'
    T.append(s)
print(json.dumps([t + '\n' for t in T]))
