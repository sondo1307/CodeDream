import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

random.seed(274)
for s in ["abcd","abcde","Ab1cdefg","Ab1cdef","ABCDEFGH1","abcdefgh","Ab1 cdefgh","a b c d e","A1b2C3d4","12345678","Aaaaaaaaaa1"]: T.append(s+"\n")
T.append(rs(100000,L+U+D)+"\n")
s=list(rs(100000,L+U+D)); s[50000]=" "; T.append("".join(s)+"\n")
T.append(rs(99999,L+D)+"\n")
T.append(rs(7,L+U+D)+"\n")
print(json.dumps(T))
