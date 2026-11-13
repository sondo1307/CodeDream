import json,random,subprocess,os,sys,math
D=os.path.dirname(os.path.abspath(__file__))+"/.."
C=os.path.basename(__file__)[:-3]
random.seed(sum(map(ord,C)))
R=random.randint
def arr(a):return "%d\n%s\n"%(len(a)," ".join(map(str,a)))

def g(n,L,lo=None):
    lo=-L if lo is None else lo
    return [R(lo,L) for _ in range(n)]
def h(k,a):return "%d %d\n%s\n"%(len(a),k," ".join(map(str,a)))
T=[h(1,[5]),h(2,[5]),h(2,[0]),h(10**6,[10**6,-10**6,0,999999]),h(1,g(100,10**6)),h(2,[1,2,2,-2,6,-4,3,3]),h(3,g(30,10)),h(5,g(1000,20)),h(7,[0]*100000),h(10**6,g(40000,10**6)),h(2,g(40000,10**6)),h(3,[3*R(-333333,333333) for _ in range(40000)]),h(999983,g(10,10**6)),h(4,[-4,-8,1,-12,-16,-20]),h(2,g(100000,1))]

out=[]
for i in T:
    o=subprocess.run(["python3",D+"/loigiai/"+C+".py"],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+"/test-sinh/"+C+".json","w"),indent=1)
print(C,len(out),[o[:30] for _,o in out])
