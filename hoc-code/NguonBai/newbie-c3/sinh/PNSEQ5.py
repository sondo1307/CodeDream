import json,random,subprocess,os,sys,math
D=os.path.dirname(os.path.abspath(__file__))+"/.."
C=os.path.basename(__file__)[:-3]
random.seed(sum(map(ord,C)))
R=random.randint
def arr(a):return "%d\n%s\n"%(len(a)," ".join(map(str,a)))

def g(n,L,lo=None):
    lo=-L if lo is None else lo
    return [R(lo,L) for _ in range(n)]
def ns(n,L):return [R(1,L)*random.choice((1,-1)) for _ in range(n)]
T=[arr([5]),arr([-5]),arr([1,-1]),arr([1,1]),arr([1,2,2,-2,3,-4,3,3]),arr([1,-1]*40000),arr([-10**6,10**6]*17000),arr([7]*100000),arr(ns(40000,10**6)),arr(ns(20,3)),arr(ns(1000,10)),arr([1,-1]*10+[1,1]+[-1,1]*20),arr([-3]*5+[3,-3]*7),arr(ns(80000,1)),arr([2]+[1,-1]*39999+[-1])]

out=[]
for i in T:
    o=subprocess.run(["python3",D+"/loigiai/"+C+".py"],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+"/test-sinh/"+C+".json","w"),indent=1)
print(C,len(out),[o[:30] for _,o in out])
