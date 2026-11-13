import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

random.seed(288)
for s in ["a","abcdefghijklmnopqrstuvwxyz","ABCDEFGHIJKLMNOPQRSTUVWXYZ","abcdefghijklmnopqrstuvwxy","The quick brown fox jumps over a lazy dog","The quick brown fox jumps over a lay dog","AbCdEfGhIjKlMnOpQrStUvWxYz"]: T.append(s+"\n")
T.append(rs(100000,L+U+" ")+"\n")
T.append(rs(99999,(L+U).replace("q","").replace("Q",""))+"\n")
s=list(rs(99999,"ab ")); s.append("ZYXWVUTSRQPONMLKJIHGFEDCcdefghijklmnopqrstuvwxyz"); T.append("".join(s)[:100000]+"\n")
while len(T)<15: T.append(" ".join(rs(random.randint(1,10),L+U) for _ in range(random.randint(5,15)))+"\n")
print(json.dumps(T))
