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

T('4\n1 2 3 4\n');T('4\n5 5 9 9\n');T('4\n-1000000000 1000000000 1000000000 -1000000000\n')
T('5\n3 3 3 3 4\n');T('6\n1 1 2 2 3 3\n');T('8\n'+arr(range(8,0,-1))+'\n');T('4\n-5 -5 -7 -7\n')
for k in range(4):
    n=R(4,20);T('%d\n%s\n'%(n,arr([R(-10,10) for _ in range(n)])))
n=25000;T('%d\n%s\n'%(n,arr([R(-10**9,10**9) for _ in range(n)])))
n=25000;T('%d\n%s\n'%(n,arr([R(-3,3) for _ in range(n)])))
n=25000;T('%d\n%s\n'%(n,arr([10**9 if i%2 else -10**9 for i in range(n)])))
n=25000;T('%d\n%s\n'%(n,arr([7]*(n-1)+[8])))

while len(tests)>15: del tests[7]
out=[[i,run(i)] for i in tests]
json.dump(out,open(D+'/test-sinh/'+MA+'.json','w'),indent=1,ensure_ascii=False)
print(MA,len(out),[o[:30] for _,o in out])
