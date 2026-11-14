s1, s2 = input().split()
n1 = len(s1) // 2
n2 = len(s2) // 2
print(len(s1) + len(s2))
print(abs(len(s1) - len(s2)))
print(s1 + s2[::-1])
print(s1[0] + s2[0] + s2[-1] + s1[-1])
print(s1[:n1] + s2[n2:] + s2[:n2][::-1] + s1[n1:][::-1])
