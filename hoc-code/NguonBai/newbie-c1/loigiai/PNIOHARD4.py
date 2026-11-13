c,x=input().split();x=int(x)
p=(ord(c)-97-x)%26;p=25-p;p=(p+x)%26
print(chr(97+p))
