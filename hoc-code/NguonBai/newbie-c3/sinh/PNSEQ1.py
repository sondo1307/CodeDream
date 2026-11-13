import json,random,subprocess,os,sys,math
D=os.path.dirname(os.path.abspath(__file__))+"/.."
C=os.path.basename(__file__)[:-3]
random.seed(sum(map(ord,C)))
R=random.randint
def arr(a):return "%d\n%s\n"%(len(a)," ".join(map(str,a)))

def g(n,L,lo=None):
    lo=-L if lo is None else lo
    return [R(lo,L) for _ in range(n)]
T=[arr([5]),arr([-10**6]*7),arr([1,2,2,2,1,1,1,1]),arr(list(range(10))),arr(g(20,2)),arr(g(100,1)),arr(g(1000,3)),arr([7]*100000),arr(g(40000,10**6)),arr(g(100000,1)),arr([1,2]*50000),arr([3]*99999+[4]),arr([4]+[3]*99999),arr(g(50,0)),arr(g(10,10**6))]

out=[]
for i in T:
    o=subprocess.run(["python3",D+"/loigiai/"+C+".py"],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+"/test-sinh/"+C+".json","w"),indent=1)
print(C,len(out),[o[:30] for _,o in out])
