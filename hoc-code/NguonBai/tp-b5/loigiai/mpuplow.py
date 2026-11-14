s = input().rstrip('\r\n')
i = int(input())
j = int(input())
print(s[:i-1] + s[i-1:j].swapcase() + s[j:])
