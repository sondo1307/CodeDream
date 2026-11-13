import sys, random
i = int(sys.argv[1]); random.seed(20000 + i)
fixed = ["A", "AA", "ZA", "AAAAAAAAAA", "ABC", "CBA", "AABB", "ZZYYXX", "ABCDEFGH", "AAABBBCCDD", "QWERTYU", "AAAAABBBBB", "HELLOWRD"]
if i < len(fixed): s = fixed[i]
else: s = "".join(random.choice("ABCDE") for _ in range(9))
print(s)
