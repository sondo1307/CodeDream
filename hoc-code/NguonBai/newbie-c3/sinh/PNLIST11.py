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

T('1 1\n2\n');T('1 1\n3\n');T('1 1\n0\n');T('5 3\n1 3 5 7 9\n');T('5 5\n2 4 6 8 10\n');T('6 2\n-2 -3 -4 -5 6 7\n')
T('4 1\n-1000000000 1 2 3\n');T('4 2\n1000000000 999999999 1000000000 5\n')
for k in range(4):
    n=R(2,20);T('%d %d\n%s\n'%(n,R(1,n),arr([R(-20,20) for _ in range(n)])))
n=25000;T('%d %d\n%s\n'%(n,8000,arr([R(-10**9,10**9) for _ in range(n)])))
n=25000;T('%d %d\n%s\n'%(n,n,arr([R(-10**9,10**9) for _ in range(n)])))
n=25000;T('%d %d\n%s\n'%(n,1,arr([2*R(-10**8,10**8)+1 for _ in range(n)])))

while len(tests)>15: del tests[7]
out=[[i,run(i)] for i in tests]
json.dump(out,open(D+'/test-sinh/'+MA+'.json','w'),indent=1,ensure_ascii=False)
print(MA,len(out),[o[:30] for _,o in out])
