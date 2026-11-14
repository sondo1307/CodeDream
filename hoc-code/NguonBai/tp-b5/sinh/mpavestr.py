# Sinh test cho mpavestr
import json, random, string
random.seed(178)
T = ['python', 'a', 'z', 'az', 'abc', 'zzzzzzzzzz', 'codedream', 'aaaaaaab', 'xyz', 'hello']
for k in [7, 50, 1000, 100000]:
    T.append(''.join(random.choice(string.ascii_lowercase) for _ in range(k)))
T.append('a' * 99999 + 'z')
print(json.dumps([t + "\n" for t in T]))
