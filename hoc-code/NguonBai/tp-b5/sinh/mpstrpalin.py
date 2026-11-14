# Sinh test cho mpstrpalin
import json, random, string
random.seed(180)
h = ''.join(random.choice(string.ascii_lowercase) for _ in range(500))
T = ['hah', 'abc', 'a', 'aa', 'ab', 'abba', 'abca', 'racecar', 'racecat', 'Aa', 'level', h + h[::-1], h[:499] + 'x' + h[:499][::-1], h + h, 'z' * 1000]
print(json.dumps([t + "\n" for t in T]))
