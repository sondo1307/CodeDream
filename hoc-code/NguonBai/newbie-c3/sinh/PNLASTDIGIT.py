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

T('1\n7\n');T('1\n-9\n');T('1\n0\n');T('1\n1000000\n');T('1\n-999999\n');T('3\n-3 -7 -1\n');T('4\n5 3 7 9\n');T('3\n2 5 1\n')
for k in range(4):
    n=R(2,20);T('%d\n%s\n'%(n,arr([R(-30,30) or 1 for _ in range(n)])))
n=1000;T('%d\n%s\n'%(n,arr([R(-10**6,10**6) for _ in range(n)])))
n=1000;T('%d\n%s\n'%(n,arr([R(1,10**6) for _ in range(n)])))
n=1000;T('%d\n%s\n'%(n,arr([(-1)**R(0,1)*(10*R(0,10**5)+R(0,1)*2+1) for _ in range(n)])))

while len(tests)>15: del tests[7]
out=[[i,run(i)] for i in tests]
json.dump(out,open(D+'/test-sinh/'+MA+'.json','w'),indent=1,ensure_ascii=False)
print(MA,len(out),[o[:30] for _,o in out])
