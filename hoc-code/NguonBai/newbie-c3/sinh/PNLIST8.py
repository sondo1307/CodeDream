import json,random,subprocess,os,sys
D=os.path.dirname(os.path.abspath(__file__))+'/..'
MA=os.path.splitext(os.path.basename(__file__))[0]
random.seed(sum(map(ord,MA)))
def run(i):
    return subprocess.run(['python3',D+'/loigiai/'+MA+'.py'],input=i,capture_output=True,text=True).stdout
def arr(a): return ' '.join(map(str,a))
tests=[]
def T(i): tests.append(i)
R=random.randint

def std(V=10**9,N=25000,head=lambda n:str(n),lo=None):
    lo=-V if lo is None else lo
    T(head(1)+'\n'+str(R(lo,V))+'\n')
    T(head(1)+'\n0\n')
    T(head(5)+'\n'+arr([V]*5)+'\n')
    T(head(5)+'\n'+arr([lo]*5)+'\n')
    T(head(6)+'\n'+arr([7]*6)+'\n')
    T(head(8)+'\n'+arr(range(1,9))+'\n')
    T(head(8)+'\n'+arr(range(8,0,-1))+'\n')
    for k in range(4):
        n=R(2,20); T(head(n)+'\n'+arr([R(max(lo,-20),20) for _ in range(n)])+'\n')
    n=R(50,1000); T(head(n)+'\n'+arr([R(lo,V) for _ in range(n)])+'\n')
    n=N; T(head(n)+'\n'+arr([R(lo,V) for _ in range(n)])+'\n')
    n=N; T(head(n)+'\n'+arr([R(max(lo,-100),100) for _ in range(n)])+'\n')
    n=N; T(head(n)+'\n'+arr([V if i%2 else lo for i in range(n)])+'\n')
std(head=lambda n:'%d %d'%(n,R(1,7)))
T('3 100000\n1 2 3\n')
T('4 1\n-5 -3 0 7\n')
T('5 3\n-3 -6 -9 1 2\n')
T('3 100000\n1000000000 -1000000000 100000\n')

while len(tests)>15: del tests[7]
out=[[i,run(i)] for i in tests]
json.dump(out,open(D+'/test-sinh/'+MA+'.json','w'),indent=1,ensure_ascii=False)
print(MA,len(out),[o[:30] for _,o in out])
