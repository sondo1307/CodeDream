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

T('1 1\n0\n');T('1 5\n5\n');T('1 -5\n6\n');T('1 1\n-1000000000\n');T('1 1000000000\n1000000000\n');T('3 -3\n1 2 -3\n');T('2 2\n-1 -2\n')
for k in range(4):
    n=R(2,20);x=R(-10,10) or 3;T('%d %d\n%s\n'%(n,x,arr([R(-20,20) for _ in range(n)])))
n=25000;T('%d %d\n%s\n'%(n,1,arr([10**9]*n)))
n=25000;T('%d %d\n%s\n'%(n,-10**9,arr([R(-10**9,10**9) for _ in range(n)])))
n=25000;T('%d %d\n%s\n'%(n,7,arr([R(-10**9,10**9) for _ in range(n)])))
n=25000;T('%d %d\n%s\n'%(n,R(1,1000),arr([-10**9]*n)))

while len(tests)>15: del tests[7]
out=[[i,run(i)] for i in tests]
json.dump(out,open(D+'/test-sinh/'+MA+'.json','w'),indent=1,ensure_ascii=False)
print(MA,len(out),[o[:30] for _,o in out])
