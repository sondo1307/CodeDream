import random,json,string
L=string.ascii_lowercase;U=string.ascii_uppercase;D=string.digits
def rs(n,al): return "".join(random.choice(al) for _ in range(n))
T=[]

for n in [1,2,3,4,5,6,7,8,10,12,14,16,18,19,20]: T.append("%d\n"%n)
print(json.dumps(T))
